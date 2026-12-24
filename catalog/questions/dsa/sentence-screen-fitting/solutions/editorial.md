## Type every word

The words don't fill the lines evenly. Each line may end with a few empty columns, so dividing the size of the screen by the size of the sentence gives the wrong count.

The simplest way is to do what the question says. Keep the room left on the current line. The next word needs its own letters, plus one column for a space unless it is first on the line. If it fits, type it. If it doesn't, end the line and try the same word on the next one.

The picture below walks the first example. Grey boxes are the room left. Watch line 2: `ccc` finishes a copy there, and `a` follows it on the same line.

<figure data-figure="type-words"></figure>

This follows the rules exactly, so it is correct. Leaving out the space is the usual slip: `a` and `b` would seem to fit on a line of 2, but `a b` needs 3.

The cost is the problem. With one-letter words, a line of 20,000 columns holds 10,000 words. On 20,000 lines that is 200 million words to type. It takes O(rows × cols) time and O(1) space.

## Jump line by line

Look at the start of a line. All of its room is free, and we know which word comes next. Nothing typed above it can change how it fills up.

So two lines that start with the same word hold the same text. A sentence has at most 100 words, so there are at most 100 different lines, however tall the screen is.

Type one line for each word it could start with, and save two facts about it:

- which word the next line starts with, which is the first word that didn't fit;
- how many copies finish on it, which is how many times the last word was typed.

The picture below does this for the same three words. These are trial lines, not lines of the screen.

<figure data-figure="line-per-start"></figure>

Now go down a screen of seven lines. For each line, read the saved row of its first word. Add its finished copies, then move to the word it names for the next line. Saved next steps like these are often called a jump table.

Each colour below is one starting word. Watch the colours repeat: line 4 starts with `a` again, so it is line 1 again.

<figure data-figure="walk-lines"></figure>

### Why it's correct

The first line starts with word 0. Each saved row names the true first word of the next line, so every line is read from the right row. A copy is counted on the line where its last word is typed, and nowhere else. A copy may start on one line and finish on another, and it still counts once.

A copy begun but not finished adds nothing. On `["ten", "nine"]` with 3 lines of 4 columns, `ten` is typed twice but `nine` only once. The answer is 1.

One line can finish many copies. With `["x"]` and 10 columns, a line holds five, so save a count and not just yes or no.

If some word is longer than a line, no copy can finish. The code returns 0 at once.

### Cost

There are `n` trial lines, and each types at most `cols` characters. The walk does one lookup for each line. That is O(n × cols + rows) time. For the one-letter words above, it types 1 million words instead of 200 million.

Two numbers are saved for each word, so the space is O(n).
