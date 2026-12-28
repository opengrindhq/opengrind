## Table of substring values, read from each start

A query doesn't say which substring it wants. It gives two numbers and a rule, and there can be 100,000 queries over 10,000 digits.

### Turn each query into one value

XOR compares two numbers digit by digit. It writes a one where they differ and a zero where they match.

So `v ^ first = second` leaves no choice. Where `first` and `second` differ, `v` must have a one. Where they match, it must have a zero. That is exactly `first ^ second`.

The picture below works this out for the three queries of the last example.

<figure data-figure="needed-value"></figure>

### Search once per query

Now each query asks: where is the shortest substring worth `v`? The simplest way is to write `v` in binary and scan the string for it.

That is correct, but every query scans the same string again. With 100,000 queries over 10,000 positions, that is about a billion places to check. The string never changes, so we should read it once.

### Read the string once

Before the first query, build a table that maps each value to its shortest substring. A table that finds an entry by its key like this is called a hash map.

Fix a start and read to the right. One more digit doubles the value and adds the digit, so each substring costs one small step. If its value is new, the table keeps it. If the value is already there, the shorter substring wins.

The picture below fills the table for `s = "0100"`. Watch the crosses in the grid. `0100` and `100` are both worth 4, and the shorter one takes the entry.

<figure data-figure="fill-table"></figure>

Then each query is one lookup. The picture below answers the three queries from the finished table.

<figure data-figure="answer-queries"></figure>

### Stop after 30 digits

Reading from every start to the end of the string would give about 50 million substrings. Most of them can never be an answer.

Both numbers in a query are at most 10^9, which is below 2^30. Each fits in 30 binary digits, so `v` does too. The shortest substring worth `v` has no extra zeros in front, so it is never longer than 30. From each start we read 30 digits and stop.

Stopping at 29 is one too few. The test `thirty-ones` needs all 30.

### Why it's correct

Every substring of up to 30 digits is read, so no possible answer is missed. For each value, a substring takes the entry only when it is strictly shorter. So the shortest one ends up there.

Starts are tried from left to right. When two substrings tie, the earlier start is already in the table, and an equal length doesn't replace it. Replacing on a tie is the usual slip. On `s = "0110"` with the query `[0, 1]`, it returns `[2, 2]`, but the answer is `[1, 1]`.

Zero needs care too. Substrings that start with 0 look useless, because a shorter one has the same value. The single digit `0` is the exception: it is the shortest way to spell zero.

### Cost

Each of the `n` starts reads at most 30 digits, and each of the `q` queries does one lookup. A lookup takes constant time on average, so the time is O(n × 30 + q). For the largest input that is about 400,000 steps.

The table holds at most one entry for each substring read, so the space is O(n × 30).
