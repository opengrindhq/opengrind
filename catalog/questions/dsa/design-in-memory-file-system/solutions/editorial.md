## One table of full paths

Keep a set of every folder's full path, and a map from each file's full path to its text. Writing and reading a file are single lookups. A listing scans every stored path, keeps the names that sit directly inside the folder, and sorts them. With at most 300 calls there are at most 300 stored paths, so each scan is short. At these limits this version is fast enough, and it is the simplest correct design.

## Tree of folders

The natural design makes each folder a node. A node keeps its child folders and its files in tables keyed by name. A path is then a walk from the root, one name at a time. `mkdir` walks down and creates any folder that is missing. A write walks to the folder that holds the file and adds the text to the end of what is there. A listing walks to the folder and sorts its names. Each call costs the length of its path plus the names it lists, and nothing else is searched.

## Walkthrough

Take the first example: make `/tools/hammers`, write `saw` to `/tools/hammers/notes`, list `/tools`, and read `notes`.

- `mkdir` walks from the root. `tools` does not exist, so it is created. Then `hammers` is created inside it.
- The write walks root, then `tools`, then `hammers`. The file `notes` is created there and holds `saw`.
- `ls /tools` walks to `tools` and lists its one child, `hammers`.
- The read walks to `hammers` and returns the text of `notes`, which is `saw`.
