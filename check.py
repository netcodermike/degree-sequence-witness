from pathlib import Path
from tempfile import TemporaryDirectory
import json
import subprocess
import sys

root = Path(__file__).resolve().parent
spec = json.loads((root / "check.json").read_text(encoding="utf-8"))
command = [sys.executable if item == "{python}" else item for item in spec["command"]]
result = subprocess.run([*command, "sample.json"], cwd=root, check=True, capture_output=True, text=True)
report = json.loads(result.stdout)
assert all(report[key] == value for key, value in spec["expected"].items()), report
invalid = subprocess.run([*command, "check.json"], cwd=root, capture_output=True, text=True)
assert invalid.returncode == 2 and invalid.stderr, "Malformed input was accepted"

def run_case(values, *, error=None):
    with TemporaryDirectory() as directory:
        path = Path(directory) / "case.json"
        path.write_text(json.dumps(values), encoding="utf-8")
        result = subprocess.run([*command, str(path)], cwd=root, capture_output=True, text=True, timeout=30)
    if error is not None:
        assert result.returncode == 2 and error in result.stderr, result
        return None
    assert result.returncode == 0, result
    return json.loads(result.stdout)

directory = subprocess.run([*command, "."], cwd=root, capture_output=True, text=True, timeout=30)
assert directory.returncode == 2 and directory.stderr and "Unhandled exception" not in directory.stderr, directory

from collections import Counter
degrees = [1]*400 + [0,0]
result = run_case({"degrees": degrees, "include_components": True})
assert result["graphical"] and result["edge_count"] == 200, result
edges = [(edge["u"], edge["v"]) for edge in result["edges"]]
assert edges == [(vertex, vertex+1) for vertex in range(0, 400, 2)], edges
counts = Counter(vertex for edge in edges for vertex in edge)
assert [counts[i] for i in range(len(degrees))] == degrees
assert result["components"] == [list(edge) for edge in edges] + [[400], [401]], result
result = run_case({"degrees": [3,3,1,1]})
assert not result["graphical"] and result["reason"] == "insufficient_remaining_neighbors", result

print("Sample, invalid input, and regression checks passed.")
