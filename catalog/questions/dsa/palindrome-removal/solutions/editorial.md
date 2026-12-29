## Interval dynamic programming

A move closes a gap, and that can bring together values that were far apart. So the order of the moves matters, and it isn't clear which block should go first.

The simplest way is to try every palindrome as the first move, then every one in the list that is left, and so on. That is correct, but the number of orders grows exponentially, which is hopeless for 100 values.

A tempting shortcut is to always remove the longest palindrome at the front. The picture below tries it on the fourth example, `[7, 5, 9, 7]`. Watch the two 7s.

<figure data-figure="front-first"></figure>

It takes 4 moves, but 2 are enough. Remove the 9 first, and `7 5 7` closes up into one palindrome.

### Let equal ends wait for each other

Look at the move that removes the first value of a stretch, which is a run of neighbouring places. That move ends in an equal value, or it takes the first value alone. Until then both ends stand still, so everything between them is a smaller problem of its own.

The values between two equal ends don't all have to go. They only have to be thinned until what stays is a palindrome, or nothing. Then the ends and what stays leave in one move.

How few moves can thin them? The picture below works it out on a longer list, one choice at a time. The mate is the equal value that a staying value is matched with.

<figure data-figure="thin-out"></figure>

We don't know which value should be the first to stay, or which mate it should have. So the code tries them all, and also tries letting nothing stay. A value may stay with no mate only when it is the centre.

### Solve short stretches first

Every count above is about a shorter stretch. So we keep four tables, each with a cell for every stretch from place `i` to place `j`:

- `fewest` is the answer for the stretch.
- `inside` is the moves needed to thin what is between `i` and `j`.
- `kept` is the same count once we decide that `i` stays: its mate is somewhere before `j`, or it is the centre. Nothing after the mate stays.
- `together` is `inside` plus 1, when the values at `i` and `j` are equal. For a single value it is 1.

To fill `fewest`, try each place `last` where the first value's move could end. Add `together` up to `last` and `fewest` for what comes after it. In the first example, `[1, 2, 1, 3]`, the two 1s leave with the 2 in 1 move. The 3 after them takes 1 more.

The picture below fills `fewest` for the fourth example. Watch the last step, where two choices compete.

<figure data-figure="stretches"></figure>

Building long stretches from short ones like this is called interval dynamic programming.

### Why it is correct

The first value leaves in some move, and that move ends at some place. No earlier move can cross that place, because the value there is still standing. So the part before it and the part after it never mix, and their counts add up. We try every such place.

Between two ends the same argument holds for each value that stays. Nothing is missed, because every choice of what stays has a first value. That value is either alone, as the centre, or has a mate, the last value that stays.

A common slip is to clear everything between the ends before pairing them. On `[4, 9, 4]` that gives 2, but the 9 can stay in the centre, so the answer is 1.

### Cost

There are about `n²/2` stretches. Each one tries up to `n` places in three short loops, so the time is O(n³). For 100 values that is about half a million small steps. The four tables take O(n²) space.

### A shorter way to write it

Take the best way to clear everything between two equal ends. Its last move removes a palindrome. Leave that palindrome standing, and it can go with the ends instead. So `together` is just `fewest` for the part between, or 1 if that part is empty. One table is then enough, at the same cost.
