## Pattern

Dynamic programming over the different damages in ascending order: cast or skip each one, with a binary search for the last earlier damage that fits.

## Key insight

In ascending order, the damages that fit with the current one are always the first few. The best total never goes down from one box to the next, because we can always skip. So one box, at the last damage that fits, is all that casting needs.

## Questions that lead there

1. Show `question`. If you cast the 12, which spells can't be cast? If you cast one 13, what about the other two?
2. So how many of the 13s should you cast? What does each different damage add up to?
3. Would you cast the group with the largest total first? Show `largest-group`, then step through it. What did that group rule out?
4. Which sets of damages are allowed? Show `every-set`, then step through it. How many sets are there with one more damage?
5. Now decide the damages from the lowest up. If you skip this one, what is the best total? If you cast it, which earlier damages fit?
6. Show `look-back`, then step through it. Before each step, ask which damages turn green and which are crossed out.
7. How many earlier damages does that check for the last of 100,000?
8. Show the first stage of `one-box`. Where do the green damages stand, and why?
9. Show the second stage. Why does the box under 3 hold 6? Can a box ever be less than the one before it?
10. So which green box do you need? Show the last stage.
11. The damages are sorted. How do you find the last one that fits without checking each?
12. Show `cast-or-skip`, then step through it. Before each step, ask what the two arrows will bring and which one wins.

## Traps

- **Casting the group with the largest total first.** Ask what the 6s rule out, and what those spells would have made. Let them run `greedy-trap`.
- **Letting damages two apart both be cast.** Ask which damages a spell of damage 3 rules out. Let them run `two-apart`.
- **Ruling out damages three apart.** Ask whether 1 and 4 clash. Let them run `wide-gaps`.
- **Deciding spells one by one, not groups.** Ask whether two spells of damage 5 clash. Let them run `twin-spells`.
- **Always adding to the box two back.** That treats every two neighbours in the sorted list as a clash. Ask what casting 7 rules out in 1, 4, 7. Let them run `wide-gaps`.
- **Always casting, never skipping.** Ask what the box for 3 should hold in 2, 2, 2, 3. The same slip fails `large-clustered`.
- **Adding in a 32-bit integer.** Ask how large 100,000 spells of a billion can get. Let them run `large-random`.

## Prerequisites

- Adding up equal items with a hash map.
- Binary search on a sorted list, including what it returns when the value is missing.
- Filling a list of best answers, each from earlier ones.
