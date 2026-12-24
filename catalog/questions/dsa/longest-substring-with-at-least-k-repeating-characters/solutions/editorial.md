## Check every substring

Adding one letter can spoil a substring, and adding more can repair it. With `k = 2`, `aa` qualifies, `aab` doesn't, and `aabb` does. So we can't stop at the first failure.

The simplest way is to try everything. Fix a start, add one letter at a time, and keep a count of each letter. Whenever every count reaches `k`, note the length.

The picture below does this on `abbbcaa` with `k = 2`. The grid has one cell for every substring. Each step fills the row of one start.

<figure data-figure="every-run"></figure>

It is correct, because no substring is skipped. But a string of 10,000 letters has about 50 million substrings, and each check reads up to 26 counts. That is O(26 · n²) time, which is too slow. The counts take O(26) space.

## Split at weak letters

Count the letters of the whole string first. In `abbbcaa` the `c` appears once, and `k` is 2. Call such a letter weak.

A substring can't hold more copies of a letter than the string does. So no substring that qualifies can take in that `c`. One count rules out every substring with a `c` in it, before we look at any of them.

The picture below crosses those cells out. What is left lies wholly on one side of the `c`.

<figure data-figure="one-weak-letter"></figure>

So cut the string at every copy of the weak letter. Each piece is the same question on a shorter string, so solve it the same way and keep the longest answer. If a piece has no weak letter, the whole piece qualifies, and nothing inside it can be longer.

Watch the `a` in the picture below. It is not weak in the whole string. It is weak in the left piece, so that piece is cut again.

<figure data-figure="cut-pieces"></figure>

Breaking a problem into smaller ones of the same kind is called divide and conquer.

### Why it's correct

Every substring that qualifies avoids the weak letter, so it lies inside one of the pieces. No cut ever goes through it. The cutting stops only at an empty piece or at one that qualifies whole.

Three slips break it:

- **Counting only once.** A letter with enough copies in the whole string can be weak in a piece. On `abbbcaa` with `k = 2`, trusting the first counts gives 4, for `abbb`. The answer is 3.
- **Cutting only once.** On `accccb` with `k = 4`, cutting at `a` leaves `ccccb`, which still has a weak `b`. Taking or rejecting that piece as a whole gives 0. The answer is 4.
- **Asking for more than `k`.** Exactly `k` copies is enough. On `bbbbcc` with `k = 4`, the answer is 4, for `bbbb`.

### Cost

Each cut removes one letter of the alphabet from a piece for good, so no piece is cut more than 26 levels down. The pieces on one level never overlap, so counting and cutting them reads at most `n` letters. That makes O(26 · n) time.

The pieces are copies. Each level can hold up to `n` letters while the levels below it run, so the space is O(26 · n) at worst. The alphabet is fixed, so both grow in step with the length of the string.
