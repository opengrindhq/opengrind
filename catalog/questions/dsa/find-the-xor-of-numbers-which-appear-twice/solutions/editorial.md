## Look for a twin

When you read a number, you can't tell from the number alone whether it has a twin. The other copy may be far away in the list, or there may be none.

The simplest way is to go and look. Take each number and compare it with every number after it. If one of them is equal, this number appears twice, so XOR it into the answer.

The picture below does this for the fourth example, `nums = [7, 3, 6, 7, 6]`. The grid has a cell for every pair: the row is the earlier number, the column the later one. Each step settles one row.

<figure data-figure="every-pair"></figure>

Why look only ahead? Each pair must go into the answer once. The first copy finds the second, but the second finds nothing after it. If both copies searched the whole list, both would be XORed in. Then `7 ^ 7` is 0, and the pair would vanish. On `[6, 6, 9, 9]`, the test `pairs-only`, that mistake returns 0 instead of 15.

Every number is compared with all the numbers after it, so this is O(n²) time. It keeps only a few variables, so it is O(1) space. With at most 50 numbers that is fast enough. On a long list it would be slow, because it reads the same numbers again and again.

## Remember what has been read

The search looks ahead for a second copy. Turn it around: when the second copy arrives, the first has already gone by. If we remember what we have read, we don't need to search at all.

So keep a set of the numbers read so far, and an answer that starts at 0. For each number, ask whether the set has it:

1. If not, this is its first copy. Add it to the set and leave the answer alone.
2. If so, this is its second copy. XOR it into the answer.

The picture below runs this on the same list. Watch the two copies of 7: the first goes into the set, and the second goes into the answer. In the small grid, each 1 in the number flips that bit of the answer.

<figure data-figure="second-copy"></figure>

A set that finds a value in one step like this is called a hash set.

### Why it is correct

A number that appears once is never found in the set, so it never reaches the answer. A number that appears twice is found exactly once, at its second copy. So the answer is the XOR of exactly the numbers we want, each used once. XOR gives the same result in any order, so it doesn't matter which pair finishes first.

If no number repeats, nothing is ever XORed in. The answer stays 0, as the question asks.

### Two shortcuts that fail

XORing every number in the list looks tempting. But the two copies of a number cancel, so the pairs disappear and the numbers that appear once are left. That is the opposite of what we want. It returns 0 on `pairs-only` too.

XORing each different number once keeps the pairs, but lets the single numbers in. On `[1, 2, 1, 3, 4]`, the test `trap-singles-mix`, it returns 4, but the answer is 1.

### Cost

Each number is looked up once and added at most once. A lookup takes constant time on average, so this is O(n) time. If every number is different, the set holds all of them, so it is O(n) space.
