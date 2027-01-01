## Pattern

Put both strings in one form first, then slide a window of fixed length along the longer one, one place at a time.

## Key insight

Ignoring case is just lowercasing both strings once. After that, each start needs one plain comparison, and every start gets its turn, so overlapping matches all count.

## Questions that lead there

1. Show `question`. Where could a match begin? Which is the last position that leaves room for `sub`?
2. How would you check one start by hand, when `A` and `a` are the same letter? Show `every-start`, then step through it.
3. Starts 2 and 4 both match, and they share a letter. Should both count?
4. Look at the letter at position 4. How many rows cover it? How often was its case changed?
5. What could you do once, before the loop, so that case never matters again?
6. What does one start cost you now? Show `each-window`, then step through it.
7. After a match, how far should you move? Predict what happens if you jump past the whole match. Then show `jump-past`.
8. What happens when `sub` is longer than `parent`?

## Traps

- **Jumping past a match.** The built-in count does this. Let them run `overlap-trap`: the answer is 4, and the jump gives 2.
- **Stopping one start early.** Ask which start is the last with room for the substring. Let them run `whole-match`, where the only start is 0.
- **Lowercasing only one string.** With only the parent lowered, `example-1` finds nothing, because the substring is all capitals. With only the substring lowered, `example-2` finds nothing.
- **Forgetting the case altogether.** Let them run `example-2`: neither Tom nor TOM equals tom, so it returns 0.

## Prerequisites

- Looping over positions in a string, and taking a piece of it.
- Changing a string to lower case.
