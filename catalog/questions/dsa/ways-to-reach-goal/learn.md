## Pattern

Dynamic programming over a string, with one count for each spot, and repeats taken away when a letter comes back.

## Key insight

When a letter comes back, the lists that were there just before its earlier read make the same lists again. So save the counts from before each read. Move them one spot, and they are exactly the repeats to take away.

## Questions that lead there

1. Show `question`. Both picks leave one r. How many move lists is that?
2. How would you write down every list, one letter at a time? What do you start with? Show `collect`, then step through it.
3. When a letter is read, why do the old lists stay as well?
4. How big can those sets get for a path of 1,000 letters?
5. To know where a list lands after the next letter, what do you need to know about it?
6. So what could you keep for each spot in place of the lists?
7. Go back to the last step of `collect`. Which earlier row do the orange lists match?
8. The blue lists made that row. When were they there, and why are they still there?
9. So what must you save each time a letter is read? Show `counts`, then step through it.
10. Why is the orange row the blue row moved one spot?
11. In the last step, why is the blue row not the counts from the very start?

## Traps

- **Counting every choice.** Two equal letters can spell the same list, and it is counted twice. Ask: "How many lists are just r?" Let them run `two-steps-goal-one`.
- **Saving the counts only at a letter's first read.** The repeats grow each time the letter comes back, so an old save takes away too little. Let them run `same-letter-run`.
- **Saving the counts from after the read.** They include lists the letter itself had just made, so too much is taken away. Let them run `goal-at-top`.
- **Comparing with the letter just before.** A repeat needs an earlier copy of the letter, not one right next to it. Let them run `example-2`.
- **Stopping at the wall in place of leaving the line.** A move off the line ruins the list; it doesn't stay on the end spot. Let them run `left-wall`.
- **Forgetting the empty list.** Ask what the first letter is added to. Let them run `stay-put`.
- **No modulus.** Ask how big a count gets with 1,000 letters. Let them run `alternating-wide`.

## Prerequisites

- What a subsequence is: delete letters, keep the order.
- Sets, and why a set keeps one copy.
- An array of counts, and working modulo a number while adding and subtracting.
