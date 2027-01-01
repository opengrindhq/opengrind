## Pattern

Partition by kind, then merge the two lists by taking turns.

## Key insight

Once each sign has its own list, the next value of a kind is simply next in line. Take one from each in turn. When one list runs out, the rest of the other is the tail the task asks for.

## Questions that lead there

1. Show `question`. Which color is zero, and why?
2. Why do two blue values end up side by side at the end? Is that allowed?
3. Say even places hold non-negative values. What does place 0 need, and where would you look for it?
4. Show `swap-in`, then step through it. What does the bracket cover at each step?
5. At the last step the search finds nothing. What does that tell you about the values that are left?
6. Put 50,000 non-negative values before 50,000 negative ones. How far does each search go?
7. What could you prepare in one pass, so that the next value of a kind is always at hand? Show `split`, then step through it.
8. Now how do you build the answer? Show `take-turns`, then step through it.
9. When one list runs out, why can you add the rest of the other as it is?

## Traps

- **Filing zero with the negative values.** Ask: "Is zero negative in this task?" Let them run `zero-trap`.
- **Forgetting the extras.** Ask how many values the answer must have. Let them run `more-non-negative`.
- **Taking turns past the end of the shorter list.** Ask what happens when there is no negative value left to take. Let them run `repeated-signs`.

## Prerequisites

- Arrays and a single pass over them.
- Lists you can add to at the end.
