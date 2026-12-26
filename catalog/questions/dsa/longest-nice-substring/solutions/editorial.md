## Check every substring

Adding one letter can spoil a nice substring, and adding another can repair it. `aA` is nice, `aAb` isn't, and `aAbB` is. So we can't stop at the first failure.

The simplest way is to try everything. Fix a start, try every end after it, and collect the letters of that substring in a set. If each letter's other case is in the set too, the substring is nice. Keep the longest one.

The picture below does this on `bBaGAa`. The grid has one cell for every substring, and each step fills the row of one start.

<figure data-figure="every-run"></figure>

It is correct, because no substring is skipped. We replace the best only with something strictly longer. Starts are tried from left to right, so on a tie the earlier substring stays.

A string of `n` letters has about n²/2 substrings, and checking one reads up to `n` letters. That is O(n³) time. The substring and its set take O(n) space. With 100 letters it passes, but most of the work goes on substrings that never had a chance.

## Split at a letter with no partner

Look at the whole string first. In `bBaGAa` there is a `G` and no `g`. Call such a letter lone.

A substring holds only letters of the string. So any substring that takes in the `G` has no `g` either, and it can't be nice. One missing letter rules out every substring with the `G` in it, before we check any of them.

The picture below crosses those cells out. What is left lies wholly on one side of the `G`.

<figure data-figure="one-lone-letter"></figure>

So cut the string at the lone letter and leave that letter out. Each side is the same question on a shorter string, so solve it the same way. Keep the longer of the two answers. If a piece has no lone letter, the whole piece is nice, and nothing inside it can be longer.

Watch the first `a` in the picture below. It is not lone in the whole string. It becomes lone in the left piece, because the cut took its `A` away.

<figure data-figure="cut-pieces"></figure>

Breaking a problem into smaller ones of the same kind is called divide and conquer.

### Why it's correct

Every nice substring avoids the lone letter, so it lies wholly inside one of the two sides. No cut ever goes through it. The cutting stops only at an empty piece or at a piece that is nice as a whole.

Two slips break it:

- **Collecting the letters only once.** A letter with a partner in the whole string can lose it at a cut. On `aXAy`, trusting the first set gives `a`. The answer is an empty string.
- **Taking the right side on a tie.** The left side starts earlier. On `aAxbB` both sides give two letters, and the answer is `aA`, not `bB`.

### Cost

Each cut removes one letter for good, so there are at most `n` cuts and at most `2n + 1` pieces. Collecting and scanning one piece reads at most `n` letters. That makes O(n²) time. The worst case is a string like `aaaa`, where each cut takes one letter off the front.

The pieces are copies, and a piece stays in memory while its sides are solved. In that worst case they hold n + (n − 1) + … letters at once, which is O(n²) space. Passing a start and an end instead of copying brings it down to O(n).
