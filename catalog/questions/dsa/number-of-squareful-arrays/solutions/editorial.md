## Try every order of the positions

A number that fits now can leave the rest with no way to finish. So we can't build one good row and stop. We have to count them all.

The simplest way is to try every order, check its neighbours, and count the ones that work.

Equal numbers need care. Treat them as separate items first, then fix the count at the end. In the picture below, the two 4s of `[4, 4, 0]` are blue and orange. Compare the two rows that work.

<figure data-figure="every-order"></figure>

Both rows read 4, 0, 4. A value that appears `c` times can swap its copies in `c!` ways, and every arrangement is counted once for each way. So we divide by `c!` for each repeated value.

This is correct, but 12 numbers have about 479 million orders. That is O(n! × n) time and O(n) space, which is too slow.

## Table over used positions and the last one placed

Build a row from left to right. Take `[2, 2, 7, 9]`, with the first 2 in blue and the second in orange. The picture below shows two rows, each with three numbers placed.

<figure data-figure="same-finish"></figure>

What may come next depends on the last number, because only that one gets a new neighbour. What is left to place depends on which numbers are used. **So two orders with the same used numbers and the same last number can finish in exactly the same ways.** We don't need the orders themselves, only how many there are.

Keep one count for each pair: the set of used numbers, and the number placed last. In the picture below, each row is a set and each column is the last number. Watch for two orders landing in one box, and for that box moving on in a single step.

<figure data-figure="used-and-last"></figure>

The last row has every number used. Its counts add up to 4 orders. The two 2s can swap in `2! = 2` ways, so there are 2 arrangements: 2, 2, 7, 9 and 9, 7, 2, 2.

### A set as a number

The code stores each set as one number, called a bitmask. Bit `i` is 1 when position `i` is used. The first 2 and the 7 are positions 0 and 2, so their set is `0101` in binary, which is 5.

- `(used >> nxt) & 1` asks whether a position is used.
- `used | (1 << nxt)` adds a position.

### Why it's correct

Adding a number always makes the set's number larger. So when the loop reaches a set, every order that leads to it has already been counted.

Each order is built in only one way, from left to right. So it is counted once, in one box. Solving each small case once and building on it is called dynamic programming.

### Traps

- **Not dividing out equal numbers.** On `twin-pairs` that returns 8. The answer is 2.
- **Dividing by `c` instead of `c!`.** On `zeros-only`, three equal numbers have 6 orders. Dividing by 3 leaves 2, but the answer is 1.
- **Forgetting that 0 is a perfect square.** On `zeros-only` that returns 0.

### Cost

There are `2^n` sets and `n` last numbers. Each box tries up to `n` next numbers. That is O(2^n × n²) time and O(2^n × n) space. For 12 numbers it is at most about 590,000 steps.
