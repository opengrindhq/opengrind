## Try every palindrome, largest first

The size of the number is easy: we want 9s. Divisibility is the hard part, because changing one digit also changes its mirror.

Only some digits are ours to choose. Once the first half is set, and the middle digit when `n` is odd, the rest is a copy. So start with all 9s and count those free digits down by one each time. That gives every palindrome from largest to smallest. The first one that `k` divides is the answer.

The picture below does this for the second example, `n = 3` and `k = 4`.

<figure data-figure="countdown"></figure>

It is correct, because nothing larger was skipped. But watch the first row. All ten numbers failed because they end in 9, and we only changed the middle.

With `n = 100000` there are about 50,000 free digits. If the first digit is wrong, every choice of the others is tried before it changes. In the worst case that is O(n × 10^(n/2)) time, with O(n) space for the number. We need to know a digit is wrong before filling in the rest.

## Fill from the outside in, keeping the rest reachable

Call the free digits `a`, `b`, `c` from the outside in. Divisibility only asks about the remainder, and each letter adds to it separately. Raising a letter by 1 adds its place values, and only their remainder matters. Call that remainder the letter's weight.

The picture below finds the weights for the fourth example, `n = 5` and `k = 6`.

<figure data-figure="weights"></figure>

Now suppose we try a digit for `a`. It is a good digit only if `b` and `c` can bring the total to remainder 0. We don't need to know how they do it, only whether they can.

There are at most nine remainders, so we can answer that for every one of them in advance. Work from the innermost letter outwards. Each row takes the row below it and adds every digit of one more letter.

The picture below fills those rows. A 1 means "these letters can add this remainder".

<figure data-figure="inside-out"></figure>

Then choose the digits from the outside in, trying 9 first. Each try is one lookup: which remainder is missing, and can the later letters add it? Take the first digit that gets a yes.

<figure data-figure="fill"></figure>

The first 9 was crossed out without looking at a single number that starts with it. The code keeps each row as the bits of one small integer. Adding an amount to every remainder in the row is then a shift that wraps around.

Working backwards over what the later choices can do is dynamic programming. Taking the largest digit each time is a greedy choice.

### Why it's correct

Two numbers of the same length are compared at the first digit where they differ. So a larger `a` beats anything `b` and `c` can do, and the largest `a` that can be finished must be right. The same holds for each later letter.

We never get stuck. We only take a digit when some choice of the rest finishes the number. At the start one always exists: the digit `k` repeated `n` times.

The lookup is needed at every letter, not only at the last one. Take `n = 4` and `k = 5`. The inner pair adds 110 for each 1, which is a multiple of 5. No inner digit can repair a wrong outer one, so starting with 9 has no way out. The answer is 5995.

### Cost

There are about `n / 2` letters. Each one tries ten digits twice, once for its row and once to choose, and each try is constant work. That is O(n) time. The powers, weights, rows and digits are lists of at most about `n` items, so space is O(n).
