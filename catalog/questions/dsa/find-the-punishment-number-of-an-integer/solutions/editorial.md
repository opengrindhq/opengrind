## Try every way to cut the digits

For each i from 1 to n, write i × i as a string of d digits. There are 2^(d-1) places where a cut can go. For each set of cuts, read every piece as a whole number, add the pieces, and keep i if some set of cuts gives i.

With n up to 1000, a square has at most seven digits, so there are at most 64 sets of cuts. That is quick at this size. The time is O(n · 2^d · d), and the space is O(d).

## Cut one piece at a time and stop early

Walk the digits from left to right, carrying a running total of the pieces so far. For the next piece, try each length, growing it one digit at a time. A piece only gets bigger as digits are added, so once the running total passes i, every longer choice on that branch fails too, and the walk moves on.

Take i = 10. Its square is `100`. The walk tries first piece `1`, which leaves a running total of 1. The rest `00` can't reach 10 that way, so the walk backs up. Next it tries first piece `10`, which makes the running total 10. The last digit `0` adds nothing, and the digits are used up, so 10 passes.

Take i = 9, square `81`. The first piece `8` gives a total of 8. The piece `1` brings it to 9 with no digits left, so 9 passes. The piece `81` alone already passes 9, so the walk stops there.

The time in the worst case is still O(n · 2^d), but pruning cuts most branches, and the space is O(d) for the recursion.
