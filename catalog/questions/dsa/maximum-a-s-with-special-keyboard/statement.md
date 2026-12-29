You have a special keyboard with four keys: A, Ctrl-A, Ctrl-C and Ctrl-V. The screen and the clipboard both start empty.

Given `n`, return the most A characters that can be on the screen after pressing keys exactly `n` times in total.

What each key does:
- A adds one A to the end of the screen.
- Ctrl-A selects the whole screen. The screen does not change.
- Ctrl-C copies the whole screen into the clipboard, replacing what was there, but only when it comes right after Ctrl-A. Otherwise it does nothing. The screen does not change.
- Ctrl-V adds the clipboard's text to the end of the screen. With an empty clipboard it adds nothing.

You may press the keys in any order, as long as the total number of presses is exactly `n`. Selecting never makes a paste replace the text.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 50`
- Every answer fits in a 32-bit signed integer.
