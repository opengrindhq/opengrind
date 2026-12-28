## Pattern

A greedy pick of the match that finishes first, found with a running total and a set of the totals seen since the last pick.

## Key insight

The match that finishes first leaves the most room, so always pick it. A match ends here when the current total minus `target` is a total seen since the last pick. After a pick, clear the set, so nothing can reach back over it.

## Questions that lead there

1. Show `question`. The target is 4. Which subarrays sum to it? Can you pick all of them?
2. Two matches overlap and you may keep only one. Which one leaves more room for the rest?
3. How would you find the first match to finish, with no cleverness? Show `first-to-finish`, then step through it up to the first pick.
4. Look at the crossed-out cells. Which position do they all use? So how many of them could you ever pick?
5. If no subarray matches, how many additions is that for 100,000 numbers?
6. Keep one total from the front of 1, 1, 2, 1, -2, 5. What is it after each number?
7. The total is 4 now, and it was 1 before the second number. What does the part in between sum to?
8. So if the total is 4 and the target is 3, which earlier total are you looking for? Where would you keep the earlier totals?
9. You have just picked a subarray. Which of those earlier totals may the next one start after? Show `one-look`, then step through it.
10. Why does the set start with 0 in it?
11. What would happen if you never cleared the set? Show `never-cleared`, then step through it.

## Traps

- **Never clearing the set.** Ask: "Which positions has the last pick used up?" Let them run `four-ones-trap`, which then gives 3 where the answer is 2.
- **Putting 0 back after a pick.** Ask what the total before the first number has to do with a subarray that starts later. Let them run `value-limits-pair`.
- **Clearing the set and leaving it empty.** The total at the end of the pick must go in, or a match right after it is missed. Let them run `example-1`.
- **Picking the match that starts first.** Ask how many numbers it uses up. Let them run `example-4`.
- **Adding the new total before looking.** With a target of 0, every number then finds its own total. Let them run `negative-pairs`.
- **Using a sliding window.** Ask whether adding a number always makes the sum larger. Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- A hash set: adding a value, looking one up, clearing it.
