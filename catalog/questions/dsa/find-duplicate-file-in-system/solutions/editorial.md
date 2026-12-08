## Compare every pair of files

First, list every file with its full path and its contents. Then, for each file not yet grouped, scan the files after it and collect every one with the same contents. Any group with at least two files is part of the answer.

This is correct, because two files are duplicates exactly when their contents match. But with F files it makes about F² / 2 content comparisons. With 20,000 one-file directories, that is roughly 2 × 10⁸ comparisons, which is too many for Python.

## Group paths by their contents in one pass

Read each entry once. Split it on spaces: the first word is the directory, and each later word is `name(content)`. Cut the name off at the open parenthesis, drop the closing one from the content, and append the full path `directory/name` to the list stored under that content. At the end, keep only the lists with at least two paths.

Each character of the input is read a constant number of times, so the time is linear in the total length, and the space is the same. The map does the matching, so no pair of files is ever compared.

Walk through the first example, `["docs/x 1.txt(hello) 2.txt(world)", "docs/y 3.txt(hello)", "cache 4.txt(world)"]`.

| Entry | Full path | Content | Map after the entry |
|---|---|---|---|
| `docs/x` | `docs/x/1.txt` | hello | hello: [docs/x/1.txt] |
| `docs/x` | `docs/x/2.txt` | world | hello: [docs/x/1.txt], world: [docs/x/2.txt] |
| `docs/y` | `docs/y/3.txt` | hello | hello: [docs/x/1.txt, docs/y/3.txt], world: [docs/x/2.txt] |
| `cache` | `cache/4.txt` | world | hello: [docs/x/1.txt, docs/y/3.txt], world: [docs/x/2.txt, cache/4.txt] |

Keep the two lists with two paths each. The answer is those two groups, in any order.

The optimal approach runs in time linear in the total input length, with O(total length) space for the map.
