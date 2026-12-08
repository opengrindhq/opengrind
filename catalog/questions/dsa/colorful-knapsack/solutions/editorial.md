## Try every pick

Go color by color. For each color, try each of its stones that still fits in the room left. Once every color has a stone, the room left is one candidate answer. Keep the smallest one. If some color has no stone that fits at any point, that branch has no answer.

This is correct, but the work multiplies. Two stones of each of fifty colors is about 10^15 picks. Time is the product of the number of stones of each color, and space is O(m) for the search.

## Track which totals are reachable

Only the total weight matters for the colors still to come. So instead of remembering every pick, remember which totals can be reached.

Start with one reachable total: zero. For each color in turn, make a new table. From each total the old table reaches, add each stone of this color that keeps the total within `capacity`, and mark the new total as reachable. The new table replaces the old one.

After the last color, the largest reachable total is the heaviest valid pick. The unused room is `capacity` minus that total. If any color had no stone, or no total is reachable, the answer is -1.

Each color costs at most `capacity` times its number of stones, so the work is O(n * capacity). With `n` at most 100 and `capacity` at most 10,000, that is about a million steps. Space is O(capacity).

## Walk through example 1

Take `m` equal to 2, a capacity of 10, and stones 4, 5, 3 and 6, with colors 1, 2, 1 and 2.

Start with the reachable totals `{0}`. Color 1 has stones 4 and 3, so the table becomes `{3, 4}`. Color 2 has stones 5 and 6. From 3, adding 5 gives 8 and adding 6 gives 9. From 4, adding 5 gives 9 and adding 6 gives 10, which fits. The table is `{8, 9, 10}`.

The largest reachable total is 10, so the unused room is 0.
