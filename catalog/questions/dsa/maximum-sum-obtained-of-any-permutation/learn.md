## Pattern

Count how often each position is used, with a difference array, then pair greedily: largest number with largest count.

## Key insight

A number is added once for every request that covers its position, so the biggest numbers belong on the positions with the biggest counts. And a request changes the count in only two places, so two writes are enough to record it, however long it is.

## Questions that lead there

1. Show `question`. If a number sits on position 2, how many times is it added? What about position 0?
2. So what do you need to know about each position before you place anything?
3. How would you work that out with no cleverness at all? Show `count-each`, then step through it.
4. Two positions have counts 3 and 1, and you hold 9 and 5. Which goes where? Show `trade` up to the first line, ask for the sum after the trade, then show the rest.
5. What does that say about all the numbers and all the counts? Show `pair-up`, then step through it. Before the last step, ask which number is best to waste.
6. What happens to the total if two positions have the same count and their numbers trade places?
7. How many writes does the counting make for 100,000 requests that each cover 100,000 positions?
8. Walk along the positions. Where does one request change the count, and where does it leave it alone?
9. So what two things would you write down for one request? Show `two-writes`, then step through it. Ask why there is an extra box.
10. Now you have only the changes. How do you get the counts back? Show `add-up`, and check each count against the blue cells.
11. How large can the total get, and where do you take the remainder?

## Traps

- **Sorting the numbers but not the counts.** Ask which position the largest number lands on, and how many requests cover it. Let them run `rising-counts`.
- **Writing the −1 at the last position of a request.** Ask whether the request still covers that position. Let them run `lone-value`.
- **Forgetting the remainder.** Ask how large the total can get. Let them run `all-full`.

## Prerequisites

- Arrays, and ranges that include both ends.
- Sorting a list from largest to smallest.
- Adding up values while walking from left to right.
