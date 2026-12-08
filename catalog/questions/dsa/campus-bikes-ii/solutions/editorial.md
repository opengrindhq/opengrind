## Try every assignment

Hand the first worker any bike, then the second worker any bike that is still free, and so on. Each complete hand-out is one assignment. Add up its distances, and keep the smallest total seen. This is correct, but the number of hand-outs is `m!` divided by `(m - n)!`. For ten workers and ten bikes that is 3,628,800 assignments, and the search builds many partial ones on the way. The count grows much faster than the table in the next approach.

## Track the bikes taken as a bit mask

The order in which bikes were handed out does not change what is left to do. What matters is which bikes are already taken, and how many workers have them. The number of taken bikes tells you which worker is next.

Write the set of taken bikes as a bit mask: bit `j` is on when bike `j` is taken. Let `best[mask]` be the least total for giving the first few workers exactly the bikes in that mask. Start with `best[0] = 0`. For each mask, the next worker is the one whose number matches the count of bits on. Give that worker each free bike in turn, and store the cheaper total in the mask that adds the bike.

The answer is the least total among the masks that have exactly `n` bits on. Those are the ways to give all `n` workers a bike.

On the first example, workers `(0, 0)` and `(2, 1)`, bikes `(1, 2)` and `(3, 3)`: from the empty mask, the first worker costs 3 to bike 0 and 6 to bike 1. From mask `01`, the second worker costs 3 to bike 1, so mask `11` holds 6. From mask `10`, the second worker costs 2 to bike 0, so mask `11` also holds 8, which is kept out. The answer is 6.

The table has `2^m` masks, and each mask tries at most `m` bikes, so the time is O(2^m * m), about ten thousand steps at the limits. The space is O(2^m). The exhaustive approach is correct, but it does far more work than this one.
