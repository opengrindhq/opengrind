## Count again for every position

You can't name the winner until you have seen the whole string. A character that looks rare now may appear many more times later.

The simplest way is to count one position at a time. Take the character at that position, read the whole string, and count its copies. Keep the character with the largest count.

Go from the front, and replace the best only when the new count is larger. An equal count changes nothing. So on a tie, the character that appears first stays.

The picture below runs this on the fourth example, `xyzzy`.

<figure data-figure="count-each"></figure>

It is correct, but each position reads all of `s`. With 100,000 characters, that is 10 billion reads. The time is O(n²) and the space is O(1).

Look at the two positions that hold `z`. The second read of the whole string found the same count again.

## Count once, then choose in string order

Every copy of a character shares one count. So one pass can collect all the counts, adding 1 to a character's count each time it is read.

It is tempting to pick the winner in that same pass. The picture below tries it: a letter takes the lead as soon as its count goes above the leader's. Watch `z`.

<figure data-figure="too-early"></figure>

It returns `z`, but the answer is `y`. The letter that reached 2 first is not the letter that appeared first.

So finish counting, and only then choose:

1. Read `s` once and count every character.
2. Start `best` as the first character of `s`.
3. Read `s` again from the front. When a character's count is larger than that of `best`, it becomes the best.

The picture below runs both passes on the same string. In the second pass, watch what happens when `z` ties with `y`.

<figure data-figure="two-passes"></figure>

Keeping a count for each kind of item is called frequency counting. Python keeps the counts in a hash map, which finds the count stored for a character in one step. The other languages use an array with a slot for each character code.

### Why it is correct

In the second pass, every count is final. The characters are met in the order they first appear in `s`. The first one with the largest count is the starting best, or it takes over from a smaller count. After that, nothing is larger, so nothing replaces it.

### The traps

- **Replacing on a tie.** With `>=` in place of `>`, a later character takes over. On `ab` that returns `b`, but the answer is `a`.
- **Reading the counts in character order.** An array of counts runs from `0` to `9`, then `A` to `Z`, then `a` to `z`. On `zyxw`, where every count is 1, choosing in that order gives `w`. The answer is `z`.
- **Ignoring case.** In `Aa` the two letters are different, so each has a count of 1. The answer is `A`.

### Cost

Two passes read `2n` characters, and each read is constant work. That is O(n) time. There are only 62 letters and digits, so the counts take a fixed amount of space however long `s` is: O(1).
