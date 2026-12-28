## Pattern

Grouping with a hash map: one pass gives each user a set of their own minutes, then a second pass tallies the sizes of the sets.

## Key insight

A set keeps each minute once, so its size is that user's number of active minutes. The answer counts users by that size, with size 1 at index 0.

## Questions that lead there

1. Show `question`. User 3 has three entries. How many active minutes is that?
2. How would you find that number for one user, with no cleverness at all?
3. How many entries would you read that way for 10,000 users and 10,000 entries?
4. Look at one entry alone. Which users can it change?
5. So what could you keep for each user while reading the log only once?
6. The same user comes back in a minute you have already kept. What should happen? Show `gather`, then step through it.
7. Two users act in the same minute. Does it count for one of them or for both?
8. The log is read. Where do you see each user's number of active minutes?
9. The answer asks how many users have each number. What do you do with one user's number? Show `tally`, then step through it.
10. At which index is the item for exactly 1 active minute?
11. What goes wrong if you count entries and never look at the minute? Show `every-action`, then step through it.

## Traps

- **Counting actions instead of minutes.** Ask: "If one user acts three times in one minute, how many active minutes is that?" Let them run `repeat-minute-trap`.
- **Comparing only with the user's last entry.** The log is in no order, so a repeat can come much later. Let them run `example-1`.
- **One set of minutes for everybody.** Ask: "Can the same minute count for two users?" Let them run `same-minute-everyone`.
- **Adding at the index equal to the count.** Ask which item stands for 1 active minute. Let them run `example-3`.
- **Making the answer as long as the number of users.** Ask what length the statement wants. Let them run `room-to-spare`.

## Prerequisites

- Looping over a list of pairs.
- Storing and finding a value under a key in a hash map.
- Adding to a set, and knowing that it ignores repeats.
