# Degree Sequence Witness

Test whether a list of degrees can describe a simple undirected graph and build a concrete edge list when it can.

![Sample run from Degree Sequence Witness](docs/demo.webp)

## Interactive explorer

[Open the browser version](https://surfingcoder.com/apps/degree-sequence-witness/) or open `index.html` directly from a local checkout. The page runs offline without a server. Build a simple graph from vertex degrees. Highlight a vertex to trace its neighbors and check the realized degree.

Use **Download input** to save the current example as JSON for the CLI. The file contains the model inputs. Display-only settings stay in the browser. Open **Inspect results** for the numerical breakdown. The browser controls cover a bounded example. The command-line interface below supports the full input format.

![Degree sequence and graph](docs/explorer.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Each nonnegative integer is the required degree of the vertex at that zero-based array position. The Havel–Hakimi construction repeatedly joins a highest-degree vertex to the highest remaining degrees, using the original position to break ties. The witness lists edges in vertex order and keeps isolated vertices in the reported vertex count. Non-graphical sequences include an explanation code.

Set optional `include_components` to `true` to list the connected components of the returned graph. The list includes isolated vertices. A graphical degree sequence can have more than one realization.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and covers valid and invalid inputs and the optional report fields.

After building the CLI as described above, run `node --test explorer.test.cjs` with Node.js 22 or newer to check the interactive model, edge case and exported inputs against the original program.
