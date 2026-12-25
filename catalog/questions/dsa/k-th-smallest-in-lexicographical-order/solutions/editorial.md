## Walk the dictionary order one number at a time

Dictionary order puts 10 before 2, so position `k` doesn't tell you the number. Listing and sorting a billion strings would take too much time and memory.

But you can step from any number `cur` to the next one. If `10 × cur` is at most `n`, that comes next: it is the first longer number that starts with `cur`. Otherwise add one. Adding one to a number that ends in 9 leaves zeros at the end, so drop them: after 19 comes 2, not 20. And `n` itself has no number above it, so drop its last digit before adding one.

Position 1 holds the number 1. So `k - 1` of these moves reach the answer. The picture below makes 13 of them, for `n = 25` and `k = 14`.

<figure data-figure="one-by-one"></figure>

This is O(k) time and O(1) space. A move may drop several digits, but each was added by an earlier move. For `k` near a billion, that is still a billion moves, which is too slow.

## Count whole blocks and skip them

The walk above passed eleven numbers that start with 1 before it reached 2. It never needed to look at them. It only needed to know how many there were.

Call a number and every longer number that starts with it a **block**. Dictionary order keeps each block together, with its shortest number first. So if you can count a block without listing it, you can jump past it at once.

### Counting a block

The numbers that start with `cur` form one range for each length. First `cur` itself, then `10 × cur` to `10 × cur + 9`, then `100 × cur` to `100 × cur + 99`, and so on. The size of a range is its last number minus its first, plus one.

The final range may run past `n`, so stop it there. The picture below counts the three blocks we need for `n = 25`. Watch the second range of the block of 2: it holds 6 numbers, not 10.

<figure data-figure="count-block"></figure>

### Skip it, or go down

Start on 1 with `k - 1` moves to make, and count the block of `cur`.

- **The block is at most the moves left.** The answer lies past it. Jump to `cur + 1` and pay one move for each number in the block.
- **The block is larger.** The moves run out inside it, so the answer starts with `cur`. Go down to `10 × cur`, the next number in the block, and pay one move.

The picture below runs this on the same example. Under the numbers, compare the size of the block with the moves left. Three steps do the work of 13 moves.

<figure data-figure="skip-blocks"></figure>

The numbers from 1 to `n` form a tree by their digits, called a trie or prefix tree. A block is one branch of it, and we count branches without ever building the tree.

### Why it is correct

Every jump pays for exactly the numbers it passes. So `cur` and the moves left always describe the same place the slow walk would reach. With no moves left, `cur` is the answer.

Two slips are common, and `n = 13`, `k = 6` catches both. There the block of 1 holds 5 numbers, and 5 moves are left. A block that exactly fits must still be skipped, which lands on 2. Counting up to 19 instead of 13 makes the block look like 11, so the walk wrongly goes down into it.

### Cost

At each length the walk jumps at most nine times before it goes down. There are at most ten lengths, and each count adds up at most ten ranges. So the time is O(log² n), and the space is O(1). In C++ and Java, hold `cur` and the range ends in 64 bits, because `10 × cur` can pass the 32-bit limit.
