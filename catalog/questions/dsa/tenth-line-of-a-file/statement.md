You are given `text`, the whole contents of a text file. Its lines are separated by the newline character `\n`.

Return the tenth line of the file, counting the first line as line 1, without its newline. If the file has fewer than ten lines, return the empty string.

<figure data-figure="question"></figure>

How lines are counted:

- Each newline ends the line before it. Text with no newline is one line.
- A newline at the very end of the text ends the last line. It does not start another one.
- An empty line is still a line. Two newlines in a row have an empty line between them.
- Only `\n` separates lines. Every other character, including a carriage return `\r`, spaces and tabs, belongs to the line it sits in.

Return the tenth line exactly as it is, with all its spaces, tabs and carriage returns. If the tenth line is empty, the answer is the empty string, the same as for a file that is too short.

## Constraints

- `0 <= text.length <= 10^6`
- `text` may hold any characters, including letters from any language.
