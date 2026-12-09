## Split every line

Split the whole text on the newline character. The pieces are the lines in order, empty ones included, so the tenth line is the piece at index 9. If there are fewer than ten pieces, the file is too short and the answer is the empty string.

A newline at the very end of the text makes one extra empty piece. That never changes the answer: either the tenth piece is a real line, or the file has nine lines and the extra piece is empty, which is the right answer anyway.

This is correct and short, but it builds every line of the file even when only the tenth is needed. Time `O(n)` and space `O(n)`, where `n` is the length of the text.

## Stop at the tenth line

Only the first ten lines matter. Start at the beginning and search for a newline nine times, each search starting just past the one before. If a search finds none, the file has fewer than ten lines: return the empty string. Otherwise the tenth line starts where the last search left off. It ends at the next newline, or at the end of the text if there is none.

Nothing after the tenth line is read or copied. In the worst case, when the tenth line is the last one, the scan still covers the whole text, so time is `O(n)`. The only extra space is the returned line, `O(L)` where `L` is its length.

## Walkthrough

Example 1 has these lines: "boot", "load config", "open port 8080", "accept client", "read request", "parse headers", "route /home", "render page", "send 200", "close client", "accept client", "idle".

| Newline found | Line it ends |
|---|---|
| 1st | 1, "boot" |
| 2nd | 2, "load config" |
| 3rd | 3, "open port 8080" |
| 4th | 4, "accept client" |
| 5th | 5, "read request" |
| 6th | 6, "parse headers" |
| 7th | 7, "route /home" |
| 8th | 8, "render page" |
| 9th | 9, "send 200" |

After the ninth newline the tenth line starts. The next newline comes after "close client", so the answer is "close client". The last two lines are never looked at.
