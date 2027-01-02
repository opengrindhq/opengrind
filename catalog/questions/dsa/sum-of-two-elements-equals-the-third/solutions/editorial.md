## Check every triple

Two of the three values add up to the third, but nothing tells us which two. The sum can be anywhere in the list, even before the numbers that make it.

The simplest way is to try everything. Take every choice of two positions and add their values. Then scan the list for that sum at a third position.

The picture below walks the first example, `arr = [3, 8, 4, 1]`. Watch the brace: it shows how much of the list each scan reads.

<figure data-figure="every-triple"></figure>

It is correct, because it tries every choice of three positions. But each choice of two costs a scan of the whole list. For 1,000 elements, that is a million choices with up to 1,000 reads each, a billion in all. This is O(n³) time and O(1) space, which is too slow.

## Ask whether each pair's sum is in the list

Every scan asks the same kind of question: does the list hold this value? We can prepare the list once, so that each answer takes one look.

Put every value in a hash set. That is a collection that can say whether it holds a value without reading through its items. Then add each pair once and ask the set for the sum.

The picture below draws the set as a number line, on the same list. Watch where each sum lands: on a white place, or on a blue one.

<figure data-figure="where-the-sum-lands"></figure>

### Why the sum is at a third position

The set knows values, not positions. So could the sum it finds be one of the two numbers we just added?

It can't. Every value is at least 1, so a sum is larger than both numbers in the pair. If the list holds that sum, it is at a third position.

Repeats are safe too. In `[6, 3, 3]`, the set keeps a single 3. But the pairs come from the list, so the two 3s still meet and make 6.

### Why nothing is missed

In any triple, two of the positions hold the numbers being added. That pair gets its turn, and the set holds its sum. So we may say `true` at the first sum we find, but `false` only after the last pair. The next picture shows that on `arr = [1, 2, 4, 8]`.

<figure data-figure="all-pairs"></figure>

### Two traps

A pair needs two positions, so the second one starts just after the first. If it started at the same position, `[4, 2, 9]` would count 2 + 2 = 4 and return `true`. There is only one 2, so the answer is `false`.

The other trap is to test only the largest value as the sum. The picture below tries it on `arr = [10, 2, 3, 5]`. Nothing adds up to 10, so it returns `false` and never notices 2 + 3 = 5.

<figure data-figure="largest-only"></figure>

### Cost

A list of 1,000 elements has 499,500 pairs, and each takes one sum and one look. A look takes constant time on average, so this is O(n²) time. The set holds at most `n` values, so it is O(n) space.
