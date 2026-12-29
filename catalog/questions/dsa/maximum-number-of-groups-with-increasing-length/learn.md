## Pattern

A greedy pass over sorted limits, with a total compared to what one more group needs.

## Key insight

One more group costs one more use in every group, plus one to start the new group. A number fits once in each group, so it adds at most one group. With the smallest limits first, leftover uses belong to numbers with small limits, so they can still find a group they aren't in.

## Questions that lead there

1. Show `question`. Could the second group have just one number?
2. What are the shortest lengths three groups can have? How many uses is that?
3. If somebody hands you four groups with longer lengths, can you always cut them down to 1, 2, 3 and 4?
4. How would you test whether four groups can be built, with no cleverness at all? Show `build-them`, then step through it.
5. Why does the last try fail? What does each try throw away?
6. Show `one-more-row`, first stage. You have three groups and want four. How many uses does that take, and where do they go?
7. A new number arrives with a limit of a million. How many groups can it add? Show the next stage.
8. What if its limit is one too small? Who could help? Show the last stage.
9. So what do we need to remember between numbers? Show `fill-rows`, then step through it. Before each step, ask whether the row will be full.
10. Which numbers should come first, and what goes wrong otherwise? Show `wrong-order`, then step through it.

## Traps

- **Skipping the sort.** Ask: "Whose uses are left over here, and which group could still take them?" Let them run `big-limit-first`.
- **Adding up every limit first.** Ask: "Six uses are enough for lengths 1, 2 and 3. Can one number fill them?" Let them run `example-3`.
- **Starting the total again after each group.** Ask: "The last number is one use short. Was a use left over earlier?" Let them run `example-4`.
- **Comparing with the groups already built.** Ask: "Which group are you paying for, the last one or the next one?" Let them run `all-ones-five`.
- **A total that outgrows 32 bits.** In C++ or Java, ask: "How large can the total get with 100,000 limits of a billion?" Let them run `large-equal-limits`.

## Prerequisites

- Sorting a list.
- The sum 1 + 2 + … + k, which is k(k + 1) / 2.
