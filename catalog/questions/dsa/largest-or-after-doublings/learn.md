## Pattern

Show that one number must take every doubling, then try each number. Keep one OR from each side, so the OR of the others is ready at every turn.

## Key insight

A high binary place is worth more than all the places below it together. Only `k` doublings of a longest number bring a bit to the highest place within reach. So one number takes them all, and the others never change. Their OR is the OR of what comes before it and what comes after it.

## Questions that lead there

1. Show `question`. When does the OR have a 1 in a place? What does doubling do to a number's bits?
2. Show `top-bit`, then step through it. How far does the top bit climb in each row?
3. Why does 18 beat every OR with nothing in the 16s place, whatever its lower places hold?
4. So how should the doublings be spent? Which numbers could bring a bit to the highest place?
5. If two numbers are equally long, can you tell which one to double without trying both? Show `largest-first`, then step through it.
6. Show `each-choice`, then step through it. How many numbers does each turn read, and how many is that in all for 100,000 numbers?
7. Look at the orange rows. Which of them come before the blue one, and which come after?
8. How does the OR of everything before a number change when you move one position right?
9. Show `both-sides`, then step through it. Which two boxes give the OR of the others?
10. Why does the number in hand join `prefix` only after its candidate is done?

## Traps

- **Always doubling the largest number.** Ask: "Can 5 end up in the same top place as 6?" Let them run `largest-not-best`: it gives 13 instead of 14.
- **Sharing the doublings out.** Ask: "How high does the top bit get with one doubling each?" On `example-1`, one each gives 12 instead of 18.
- **Keeping the old copy of the doubled number.** Ask: "Is the 4 still in the list after it becomes 16?" On `example-1`, leaving it in the OR gives 22 instead of 18.
- **Forgetting one side.** Ask: "What is after the 5?" On `example-2`, using only the numbers before gives 10 instead of 11.
- **Adding instead of ORing.** On `example-2`, 10 + 3 + 1 is 14, but the OR is 11.
- **Shifting in 32 bits.** Ask: "How large is a billion doubled 15 times?" Let them run `big-pair-at-limit`.

## Prerequisites

- Reading a number in binary, and what OR does to each place.
- Shifting left: `x << k` doubles `x` k times.
- A running value: what it holds after each step of a loop.
