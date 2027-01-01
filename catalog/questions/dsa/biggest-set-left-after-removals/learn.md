## Pattern

Greedy with two sets: give places first to the values that have no other way in.

## Key insight

A value only one list has can be kept nowhere else. A value in both lists can use a place in either one, so it can wait for whatever is left over.

## Questions that lead there

1. Show `question`. If you remove half of a list, how many entries stay?
2. How would you find the largest set with no cleverness at all? Show `every-choice`, then step through it.
3. Four entries give 6 rows. What happens to the grid when each list has 20 entries?
4. Does keeping two copies of one value ever help?
5. In the first example, the 6 is in both lists. What can you do with it that you can't do with the 9?
6. So which values should get a list's places first? Show `all-full`, then step through it.
7. Why does the 6 stay out, and why can no set be larger?
8. What if a list has more values of its own than places? Show `spare-places`, then step through it.
9. The second list has a grey place left. Why can't the first list's lost value use it?
10. With the counts alone, how would you write the answer?

## Traps

- **One cap for both lists.** Ask: "How many values can the first list keep, whatever the second does?" Let them run `one-list-capped`.
- **Shared values counted once for each list.** Ask: "If both lists keep the 5, how many 5s does the set hold?" Let them run `flat-pair`.
- **Shared values placed first.** Ask: "If the 4 takes a place in the first list, which value does it push out?" Let them run `example-4`.
- **Shared values added without checking for room.** Ask: "Every place is taken. Where would the 6 go?" Let them run `example-1`.

## Prerequisites

- Building a set from a list, and asking whether it holds a value.
- Saying why a greedy step is safe, at least informally.
