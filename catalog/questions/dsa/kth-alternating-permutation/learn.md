## Pattern

Counting in groups. When a list is in order and we can count a group without building it, we can pass the whole group at once.

## Key insight

Permutations that start with the same numbers stand together. Odd and even must take turns, so with `a` odd and `b` even numbers left there are `a! × b!` ways to finish, or 0 when they can't take turns. Compare that count with `k`. If `k` is larger, take the count away and try the next number. Otherwise keep the number.

## Questions that lead there

1. Show `question`. What does position 7 hold? Which numbers can come first, and which can't?
2. How would you find position `k` with no cleverness at all? How many would you build when `n` is 20?
3. Do we need to see the ones before the answer, or only know how many there are?
4. Show `count-completions` at its start. 1 is first. What must go in the next place, and the one after?
5. Step once. In how many orders can the two even numbers go in? Step again. And with the odd ones?
6. Would the number of ways change if 3 were first instead of 1? Why not?
7. What goes wrong when 2 is first? Take the last step.
8. Show `walk` at its start. We want position 7, and 4 permutations start with 1. Is the answer among them?
9. Take the first step. Which position do we want now, among the cells still open?
10. Step through the rest. Before each step, say the count, and whether to pass or keep.
11. What should we check before the walk begins? Show `even-start`, then step through it.
12. How big is `50! × 50!`, and do we need its exact value?

## Traps

- **Counting only the ones that start odd.** Ask which numbers can come first when n is 2. Let them run `two-numbers-second`.
- **Not taking the count away.** After passing a group, k must become the position in what is left. Let them run `example-1`.
- **Passing a group when k equals its count.** The last permutation of a group is still inside it. Ask about position 12 of 12. Let them run `five-last`.
- **Letting the count overflow.** Ask how large 50! × 50! is. Let them run `hundred-biggest-k` in a language with fixed-size integers.
- **No check for a k that is too large.** Ask how many there are when n is 1. Where the result has a fixed size, as in Java, the walk finds nothing and returns zeros. Let them run `example-3`.

## Prerequisites

- Factorials, and why `m` numbers can be put in `m!` orders.
- Lexicographic order.
- Removing an item from a list.
