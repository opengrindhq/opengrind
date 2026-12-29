## Pattern

Pairs that share socks link them into groups. Find the groups first, then make one choice for each group.

## Key insight

A group ends in one color. Its bill is the cost of repainting every sock, minus the costs of the socks that already have the color you keep. So keep the color whose socks cost the most to repaint in total. Union-find gives the groups.

## Questions that lead there

1. Show `question`. Take the pair of socks 1 and 5 alone. Which one would you repaint, and why?
2. Socks 2 and 4 both have a pair with sock 0, but none with each other. Could they end up different?
3. So which socks must share one color? Does anything tie sock 3 to the others?
4. How would you find those groups when the pairs come one at a time? Show `join`, then step through it.
5. On the third pair, why does sock 2 get a new parent when the pair names 0 and 4? Why does nothing join on the last pair?
6. Now one group must pick a color. Would you keep the one that most socks have? Show `most-socks`, then step through it.
7. What did that rule never look at?
8. If a group keeps one color, which socks cost nothing? What does keeping that color save?
9. Show `add-up`, then step through it. Why does color 8 have two separate totals?
10. In the first group, sock 2 is the most expensive. Should the group keep its color? Show `keep-best`, then step through it.
11. Could painting a group in a brand new color ever be cheaper?

## Traps

- **Keeping the color on the most socks.** Ask what it costs to repaint the one sock that is left. Let them run `count-trap`.
- **Settling each pair alone.** Ask what happens to the first pair when the second one repaints a sock they share. Let them run `example-2`.
- **Keeping the color of the most expensive sock.** Ask what two cheaper socks of one color save together. Let them run `example-4`.
- **Joining the two ends, not their roots.** Ask what happens to sock 1 when sock 0 gets a second parent. Let them run `star-hub`.
- **Grouping by parent, not by root.** Ask whether a sock's parent is always the end of the walk. Let them run `star-hub`.
- **One set of totals for all the socks.** Ask whether two groups have to agree on a color. Let them run `example-3`.

## Prerequisites

- Following a chain of parents until it stops at a root.
- Adding up values per key in a hash map.
