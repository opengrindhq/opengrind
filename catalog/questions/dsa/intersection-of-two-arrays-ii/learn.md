## Pattern

Match two lists copy by copy, where each match uses up one copy. Keep how many copies of each value are left.

## Key insight

Each match needs one copy from each list. Which copy it takes doesn't matter, only how many are left. So count the copies in the first list, and take one off for each match in the second. A value whose count is zero has nothing left to match. A set is not enough, because it forgets how many copies there were.

## Questions that lead there

1. Show `question`. The value 6 is in both lists. How many times should it come back, and why?
2. How would you find a match for one value of the first list? Once a copy is matched, what has to happen to it?
3. Show `remove`, then step through it. Why does the pool get shorter? What does the 20 find?
4. In that picture, how much of the pool can one value make you look at? What does that cost for two long lists?
5. Does it matter which 40 you take? So what do you really need to know about each value?
6. Show `spend`, then step through it. What does a count say while the second list is being read?
7. The third 40 and the 90 are both left out. How are the two cases different?
8. When a count is zero, why can no later value change that?
9. Would it be enough to ask whether each value is in both lists? Show `sets`, then step through it. What did the sets forget?
10. What if you counted the second list instead? Would the answer change?

## Traps

- **Using a set.** Ask: "What happens when 4 shows up three times in one list and twice in the other?" Let them run `both-sides-repeat`.
- **Returning a value without using up its copy.** Ask: "The second list has three 8s and the first has one. How many come back?" Let them run `more-in-second`.
- **Rejecting the last copy.** Taking one off first and then asking for a count above zero refuses a copy that was there. Ask what a count of one allows. Let them run `single-match`.

## Prerequisites

- Lists, and a single pass over them.
- A map from a value to a number, and what a lookup in it costs.
