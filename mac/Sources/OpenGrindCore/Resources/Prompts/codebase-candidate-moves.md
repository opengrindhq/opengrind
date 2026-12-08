Reply with one JSON object and nothing else. Its `move` is one of these, and each takes the fields named:

- `open`: show a file's text in the editor. Needs `file`.
- `edit`: change a file yourself. Needs `file` and `text`. With `find`, the first place in the file that reads exactly `find` becomes `text`; without it, `text` is the whole new file.
- `ask`: send a message to the assistant. Needs `text`. It looks things up in the files as they are now (the chat shows a line for each search or read) and answers in words and code blocks. It can't change files or run anything.
- `paste`: put a code block from the newest reply that has code into a file. Needs `file` and `block` (the block's number in the reply, from one). `mode` says how it lands: `whole` makes the block the whole file, `append` puts it at the end, `lines` replaces the lines `from` to `to`.
- `run`: run the open phases' example tests, and a scale or speed-up phase's large tests. A run that passes all of them opens the next phase. Hidden tests are not run until the end.
{{HAND_IN}}
- `answer`: answer a question the task asks in words. Needs `question` (its id) and `text`.
- `finish`: you are done, or you will go no further. The judge then runs every test of the open phases, hidden ones included, once.

Leave unused fields null. Put one short line in `note` saying why you make this move. You make one move at a time and see what it did before the next.

You have a limited number of prompts to the assistant ({{MAX_PROMPTS}}) and of runs ({{MAX_RUNS}}). Past either one, the round ends.
