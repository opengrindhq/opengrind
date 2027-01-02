## Compare every pair

The answer is one position in `a`. To accept or reject a position, we must know whether its letter appears in `b`, and it could be anywhere there.

The simplest way is to look. Take the first letter of `a` and compare it with each letter of `b` in turn. If one matches, return the letter's index in `a`. If none does, move on to the next letter of `a`.

The picture below walks the fourth example, `a = "pose"` and `b = "ese"`. The grid has a cell for every comparison we might make: the row is the letter of `a`, the column the letter of `b`. Watch how many steps it takes to rule out one letter.

<figure data-figure="compare-each"></figure>

It is correct. We only leave a letter after comparing it with all of `b`, so the first match is the earliest one in `a`.

But each letter of `a` walks along `b` again. With 100,000 letters in each string and none shared, that is 10 billion comparisons. The cost is O(n × m) time, where `n` is the length of `a` and `m` the length of `b`. It takes O(1) space.

## Look up each letter in a set

Every walk along `b` asks the same thing: does `b` have this letter? And `b` never changes. So we can read it once, remember which letters it has, and answer each question from memory.

A set does that. It holds each value once, and can tell you whether it has a value without walking through all of them. Put every letter of `b` in a set. Then scan `a` from the front, and return the first index whose letter is in the set.

The picture below runs this on the same strings. The first three steps only fill the set. After that, watch the grid: one lookup now settles a whole row.

<figure data-figure="ask-the-set"></figure>

A set that finds a value by its hash, a number worked out from the value, is called a hash set.

### Why it's the first one

The set holds exactly the letters of `b`, so a lookup gives the same answer as walking along `b`. We ask in the order of `a`. When a lookup says yes, every earlier index has already been ruled out. That is why we can stop at once. In the picture, the last row stays blank: that `e` is shared too, but it comes after the answer.

Two slips break this:

- **Scanning `b` instead of `a`.** That finds the first shared letter in the order of `b`. On `a = "ba"` and `b = "ab"` it picks `a`, at index 1. The answer is 0.
- **Returning -1 at the first miss.** One missing letter says nothing about the rest. On `a = "abcdz"` and `b = "z"` that returns -1, but the answer is 4. Return -1 only after the whole scan.

### Cost

Each letter of `b` is added once, and each letter of `a` is looked up at most once. Both take constant time on average, so this is O(n + m) time.

The set holds one entry for each different letter of `b`, so it is O(m) space at most. With only lowercase English letters, it never holds more than 26.
