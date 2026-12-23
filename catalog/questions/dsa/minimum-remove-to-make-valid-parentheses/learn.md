## Pattern

Count the open brackets in one pass from the left, then fix what is left over in a second pass from the right.

## Key insight

A closing bracket that finds nothing waiting has no partner, so drop it. The count at the end says how many opening brackets are too many. Drop them from the right: after the rightmost one no other opening bracket follows, so no closing bracket loses its partner.

## Questions that lead there

1. Show `question`. Which bracket has no partner, and how can you tell?
2. How would you find the fewest removals with no cleverness at all? Show `every-set`, then step through it.
3. What does one more bracket do to the number of sets?
4. Read `)a((b)(` from the left. What is the one thing to remember as you go?
5. What does it mean when a closing bracket finds that count at zero? Could a later bracket help it? Show `count-waiting`, then step through it.
6. The count ends at two. What does that say, and what doesn't it say?
7. Which opening bracket can go without any closing bracket missing it? Show `drop-from-right`, then step through it.
8. The second one dropped stands right before `b)`. Why does that closing bracket still have a partner?
9. What if we dropped the first ones instead? Show `drop-from-left`, then step through it.
10. Why can't fewer removals work?

## Traps

- **Dropping only the extra closing brackets.** Ask what happens to an opening bracket that nothing closes. Let them run `trap-open-left`.
- **Dropping the first opening brackets.** Ask what a later closing bracket pairs with once the early ones are gone. Let them run `trap-first-open`.
- **Expecting one answer.** Ask whether `(a()` has more than one correct result. Let them run `many-answers-open`.

## Prerequisites

- Reading a string one character at a time, from either end.
- What makes a string of brackets valid.
