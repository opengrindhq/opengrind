## Pattern

Find one entry from the two smallest values, remove its effect from the whole set, and repeat on a set half the size.

## Key insight

The two smallest sums differ by the size of one entry. That gap pairs every sum with another, and the half that holds 0 is the set of sums of the other entries.

## Questions that lead there

1. Show `question`. If the array held a single entry, what would its two sums be, and how far apart?
2. How would you find the array with no cleverness at all? How many choices is that for 15 entries?
3. Which entries does the smallest sum take? Show `with-and-without`, and stop at the two smallest sums.
4. What is the smallest change that gives the next sum? So what does the gap between those two tell you?
5. Does the gap tell you the entry's sign?
6. Take any subset without that entry, and add the entry. How far does the sum move? Now show the two halves.
7. Go from the smallest sum up. Why must the smallest sum without a partner be the lower one of its pair?
8. Which half does the empty subset belong to? What does that say about the sign, and about which half to keep?
9. Show `pair-and-keep`, then step through it. Before each round ends, ask which color holds 0.
10. What if the two smallest sums are equal? Show `repeats`, then step through it.

## Traps

- **Always recording the gap as positive.** Ask: "Can the array you return make the smallest sum you were given?" Let them run `neg-one-two`.
- **Getting the sign right but always keeping the smaller half.** When the entry is negative, those sums still include it. Let them run `neg-one-two`.
- **Using the smallest gap anywhere in the list.** Ask which two sums are sure to differ by one entry. Let them run `example-4`, where 0 and 1 are neighbours but no entry is 1.
- **Pairing without counting copies.** Checking only that a partner exists uses the same sum twice. Let them run `example-3`.
- **Looking only for a gap above zero.** Two equal sums at the front mean an entry of 0. Skip them, and in the end only zeros are left, with no gap to find. Let them run `all-zero-pairs`.

## Prerequisites

- Subsets, and why `n` entries have `2^n` of them.
- Sorting, and counting copies with a hash map.
