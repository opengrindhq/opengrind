## Compare each string with each group

Two shifted strings may not share a single letter. Put ace next to xzb, and nothing says they belong together.

The simplest way is to try it. Build the groups as we go. Take each string and compare it with the first string of each group. Move that first string forward by 0, then 1, and so on up to 25. If one of these shifts gives our string, it joins the group. If no group matches, it opens a new one.

The picture below walks the second example. The grid has a row for each string and a column for each group. A cross is a comparison that failed. Green is the group the string joins, and purple is a group it opens.

<figure data-figure="compare"></figure>

It is correct, because a shift of a group's first string is a shift of everything in that group. The first string is enough.

But each string starts again from the first group. If none of the 200 strings match, that is 19,900 comparisons, each with up to 26 shifts. For `m` strings of up to `L` letters, this is O(m² × 26 × L) time. The groups take O(m × L) space.

## Key each string by its steps

A failed comparison tells us nothing about the next one. Can a string find its group without trying the others?

A shift changes every letter. But it moves them all by the same amount, so the distance from one letter to another stays the same. Measure each letter from the first letter of its own string, always counting forward. Call that count the letter's step.

The picture below measures ace and then xzb, the fourth example. Watch the shaded stretch of the alphabet: it starts in a different place, but its lengths are the same.

<figure data-figure="walk"></figure>

So both strings have the steps 0, 2, 4. Those steps, in order, are the string's key, a label to look up. Keep a table from key to strings. For each string:

1. Subtract the first letter's place from each letter's place. If the result is below zero, add 26.
2. Look up the steps in the table.
3. If they are there, add the string to that list. If not, start a new list.

The next picture runs this on the first example. In the grid, each string now fills one cell.

<figure data-figure="lookup"></figure>

A table that finds a value by its key like this is called a hash map. At the end, its lists are the answer.

### Why it is correct

A shift slides both ends of every count by the same amount, so shifted strings have equal steps. It also works the other way. If two strings have equal steps, shift one until the first letters match. Every other letter then matches too, because it is the same number of steps further on.

The key has one step for each letter. So strings of different lengths can't share a key.

### The traps in the key

The first is forgetting to go round. The picture below only subtracts, on the second example.

<figure data-figure="below-zero"></figure>

In Python, `% 26` turns −1 into 25. In C++, Java and JavaScript it leaves −1, so add 26 before taking the remainder.

The second is using only the last letter's step. On `["abd", "aed"]` both strings end 3 steps from the first letter, but the middle letters differ. They need two groups.

The third comes when the steps are joined into text. Without a separator, 0, 1, 11 and 0, 11, 1 both read 0111, so `["abl", "alb"]` lands in one group. Put a comma after each step.

### Cost

Each letter is read once, and hashing a key takes time in line with its length. So the time is O(total letters), at most 10,000 here. The table holds the strings and one step for each letter, so the space is O(total letters) too.
