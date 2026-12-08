## Replace the innermost groups until none are left

A group `k[text]` with no brackets inside its text can be expanded on its own. Expand every such group in the string, then do it again. Each pass removes one level of nesting, so the number of passes is the depth of the nesting. Each pass rebuilds the string, so the time is O(d * m), where d is the depth and m the length of the decoded text. The code is short, and with at most 30 characters in the input it is plenty fast.

## Read left to right with a stack of saved states

Read the string once. Keep the count and the text at the current level. An opening bracket saves the text and count and starts fresh. A closing bracket restores the saved text and adds the current text, repeated by the saved count. Each character is handled once and each closing bracket does one copy of the group's text, so the time is O(m + n) for the input length n and the output length m. The saved states take O(m + n) space in the worst case.

On the example `2[xy]z`, the states go like this:

| Read | Count | Text | Stack |
|---|---|---|---|
| `2` | 2 | | |
| `[` | 0 | | (, 2) |
| `xy` | 0 | xy | (, 2) |
| `]` | 0 | xyxy | |
| `z` | 0 | xyxyz | |

The answer is `xyxyz`.
