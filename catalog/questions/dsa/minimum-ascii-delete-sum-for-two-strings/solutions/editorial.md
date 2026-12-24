## Try every choice of letters to keep

A letter has to go only when the other string has no partner for it, and one pairing can block another. In `era` and `pear`, the strings can both become `er` or both become `ea`, but not both at once.

So look at what stays. The letters kept must be in both strings, in the same order. Everything else is deleted.

Start from the cost of deleting every letter. A letter we keep is saved in both strings, so its cost comes off twice:

cost = total of both strings − 2 × value kept

Now try every way to keep letters of `s1`. Check each choice by walking `s2` once, matching the letters in order. The picture below runs this on `era` and `pear`. Compare what each choice is worth with what it costs.

<figure data-figure="every-choice"></figure>

This is correct, because every way to make the strings equal keeps one of these choices. But each letter of `s1` doubles the number of choices. With `m` and `n` letters, that is O(2^m · (m + n)) time, which never finishes for 1000 letters. The space is O(m), for the choice being checked.

## Keep the most valuable shared sequence

The total never changes, so the cheapest deletions are the ones that keep the most value. We only need that one number.

Look at the last letter of each string. If they differ, they can't be kept as a pair, so at least one of them is left out. If they match, we can keep the pair. Either way, the rest is the same question on shorter beginnings of the strings. There are few of those, so solve each one once and store it in a table.

A cell holds the most value that `s1` up to its row's letter and `s2` up to its column's letter can both keep.

- If the two letters match, take the cell one up and one left, and add the letter's value.
- If they differ, take the larger of the cell above and the cell to the left.

The picture below fills the table for the same strings. Watch the last row: `ea` gives 198, but `er`, worth 215, comes down from the row above and wins.

<figure data-figure="table"></figure>

The last cell is the value kept for both whole strings. Take it off the total twice to get the cost. This is the longest common subsequence table, with each letter counted by its value instead of as one.

### Why each cell is right

When the letters differ, the larger of the two cells covers every case, because at least one letter is left out. When they match, keeping the pair never loses. If the best choice pairs one of them with an earlier copy of the same letter, use this last copy instead. The value is the same. If the best choice uses neither, adding the pair makes it better.

### The traps

The longest shared sequence is not always the most valuable. In `aaaaazzzz` and `zzzzaaaaa`, five `a`s are worth 485 but four `z`s are worth 488. Counting letters costs 976, and the answer is 970.

Deleting the smaller letter at each mismatch fails on `a` and `ba`. It deletes `a`, then has to delete `b` and `a` too, for 292. Deleting only `b` costs 98.

### The cost

There are `m` × `n` cells, and each takes a fixed number of steps, so the time is O(m · n). That is a million cells at most. A row needs only the row above it, so the code keeps two rows, and the space is O(n).
