## A full pass for each position

A character may show up again at the far end of the string. So when you read it, you can't tell yet how many copies there are.

The simplest way is to go and look. For each position, read the whole string and count that position's character. Report it if the count is above 1 and no earlier position holds the same character. That second check stops `a` from being reported once for each copy.

The picture below runs this on the first example, `banana`. Watch the last three positions.

<figure data-figure="count-again"></figure>

It is correct, but every position costs a pass over all of `s`. With 100,000 characters that is 10 billion reads. That is O(n²) time. Besides the answer, it keeps only a few variables, so the space is O(1).

Those last three positions found nothing new. Every copy of a character gives the same count.

## Count once, then report

So count each character once. One pass can do it for all of them, because each character read adds 1 to its own count and no other.

1. Read `s` once. A new character starts a count of 1, and a copy adds 1 to the count it has.
2. Go along the counts in the order they were started. Report each one above 1.

The picture below does both. Watch where a new count goes, and that it never moves.

<figure data-figure="count-once"></figure>

A map from each character to its count, also called a hash map, does step 1. This technique is called frequency counting.

### Why it is correct

After the pass, every copy has been added to its character's count. So a count above 1 means the character repeats, and a count of 1 means it does not. A count starts when its character first appears, so the counts already stand in the order the answer needs.

If nothing repeats, as in `abc`, every count is 1 and the answer is an empty list.

### The traps

- **Counting only copies side by side.** In `mississippi`, the four `i`s never touch, so this idea misses them all. The picture below shows it going wrong.

<figure data-figure="side-by-side"></figure>

- **Sorting the answer.** In `zyzy`, `z` appears first, so the answer is `z 2` and then `y 2`.
- **Reporting every count.** In `abcdefg`, nothing repeats, so nothing is reported.
- **Trusting any map to keep the order.** A Python `dict` and a JavaScript `Map` keep keys in the order they were added. A plain JavaScript object puts digits first, so `z9z9` comes out wrong. The C++ and Java code keep the order in a separate list.

### Cost

The pass reads each character once, and then each count is looked at once. That is O(n) time. The space is O(k) for `k` different characters. Here `k` is at most 36: 26 letters and 10 digits.
