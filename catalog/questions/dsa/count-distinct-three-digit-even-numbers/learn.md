## Pattern

Go through the possible answers and test each one against a count of what the list has.

## Key insight

There are only 450 even three-digit numbers. Each can be written exactly when the list has enough copies of every digit it needs.

## Questions that lead there

1. Show `question`. Which of these digits can go last? Which can't go first?
2. How would you write every number by hand, missing none?
3. With 4, 4 and 1, how many orders are there? Show `every-order`, then step through it.
4. Two different orders wrote the same number. Why, and what stops it from being counted twice?
5. Forget the list for a moment. How many even three-digit numbers are there at all?
6. Pick one of them, 114. What do you need to know about the list to say whether it can be written?
7. Show `copies`, then step through it. Why does 444 fail when the list has a 4?
8. Why does this way need no set?

## Traps

- **Asking only whether each digit appears.** Ask whether 222 can be written from 2, 4 and 6. Let them run `all-even-distinct`.
- **Counting orders, not numbers.** Ask how many different numbers four 8s can write. Let them run `eight-copies`.
- **Removing repeated digits first.** Ask whether 144 can still be written from 4, 4 and 1 after that. Let them run `example-2`.
- **Letting 0 go first.** Ask whether 000 is a three-digit number. Let them run `zeros-short`.

## Prerequisites

- Loops, and a list of ten counters.
- Taking a number apart into its digits with division and remainder.
- What a set does with a repeated value.
