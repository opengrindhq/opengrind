## Scan once with a flag

Walk through the text once, character by character. Keep two things: a flag that says whether you are inside a block comment, and the line you are building.

- Outside a block comment, `//` ends the scan of that source line, and `/*` sets the flag. Any other character goes into the line being built.
- Inside a block comment, the only thing that matters is `*/`. Once it appears, the flag clears and the scan goes on. Everything else is skipped.
- At the end of each source line, if the flag is off, the line being built is finished. Add it to the answer if it has any characters, then start a new one. If the flag is on, keep building. The text after the break joins the text before it.

Each character is looked at once, so the time is O(L), where L is the total length of the input. The answer takes O(L) space.

On the first example, `x = 1 // set x`, `y = 2 /* two`, `   and three */ z = 4`, `// nothing here`, `w = x + y`:

| Source line | Flag at start | What is kept | Flag at end | Output |
|---|---|---|---|---|
| `x = 1 // set x` | off | `x = 1 ` | off | `x = 1 ` |
| `y = 2 /* two` | off | `y = 2 ` | on | held, not yet output |
| `   and three */ z = 4` | on | ` z = 4` joins the held text | off | `y = 2  z = 4` |
| `// nothing here` | off | nothing | off | dropped, empty |
| `w = x + y` | off | `w = x + y` | off | `w = x + y` |

The answer is `["x = 1 ", "y = 2  z = 4", "w = x + y"]`.
