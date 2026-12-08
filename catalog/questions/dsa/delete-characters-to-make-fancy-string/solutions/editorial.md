# Delete Characters to Make Fancy String

A string is fancy when no letter appears three times in a row. The fewest deletions that achieve this shorten every run of equal letters to two letters, and leave every other letter alone. So the answer is fixed by the runs alone.

## Delete one letter at a time

Find the first run of three equal letters, delete one of them, and search again from the start. Repeat until no run of three is left. Each deletion shortens one run by one, so this reaches the same answer as the fewest-deletion rule.

Every pass searches from the start, and there can be up to about n deletions, so the time is O(n^2) in the worst case. The string is also copied on each deletion.

## Copy across with a run check (optimal)

Walk the string once and build the answer. Before adding a letter, look at the last two letters already in the answer. If both equal the letter being read, skip it. Otherwise add it.

Each letter is read once and each check looks at two fixed positions, so the time is O(n). The answer itself is the only extra memory, so the space is O(n).

## Walk through

Take the string xxxxxyz. The first x goes in, then the second. The third x is skipped because the last two kept letters are both x. The same happens for the fourth and fifth x. The y and the z are not equal to the letters before them, so they go in. The answer is xxyz.
