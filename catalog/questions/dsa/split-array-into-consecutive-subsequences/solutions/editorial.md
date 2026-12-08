## Scan the open runs

Keep a list of open runs. Each run remembers the value it ends at and how long it is. For each number, look through the list for runs that end one below it. If there are several, extend the shortest, because a short run is the one most likely to fall short of three. If there are none, open a new run with this number. At the end, every run must have at least three numbers.

This is correct. Each number can scan every open run, so the time is O(n^2) in the worst case. At up to 10000 numbers the scan still finishes, but the counting approach below does far less work on the same input.

## Count the unused numbers

Count how many copies of each value are still unused, and how many runs end at each value. Walk the sorted list. Skip a number whose copies have all been used already. Otherwise:

- If a run ends one below it, extend that run. Its end moves up to this number.
- If not, start a run with this number and the next two. Both must still be unused. If either is missing, the answer is `false`.

Each number is handled once, with a few counter updates, so the time is O(n) and the space is O(n).

Walk-through on example 1, `[1, 2, 3, 4, 5, 5, 6, 7]`:

1. The first `1` has no run ending at 0, so it starts a run with the unused `2` and `3`. One run now ends at 3.
2. The `2` and `3` are used, so they are skipped. The `4` extends the run that ends at 3, which now ends at 4.
3. The first `5` extends the run that ends at 4, which now ends at 5.
4. The second `5` finds no run ending at 4, so it starts a run with the unused `6` and `7`. That run ends at 7.
5. The `6` and `7` are used, so they are skipped.

Every number is placed and no run is short, so the answer is `true`.
