## Try every allowed swap

Many pairs may be swappable, but we get only one swap. It isn't clear which pair to spend it on, or whether to swap at all.

The plain way is to try them all. Take each pair of neighbours. If both digits are odd or both are even, build the string with the two swapped. Keep the smallest string seen, starting from `s` itself, because swapping nothing is allowed too.

All these strings have the same length. So the first place where two of them differ decides which is smaller.

The picture below tries every pair of `417386`. Watch the last step: the 6 moves in front of the 8, and the string still loses.

<figure data-figure="every-swap"></figure>

### Cost

There are `n - 1` pairs, and each string takes O(n) to build and compare. That is O(n²) time, with O(n) space for the strings. At 100 digits this is about ten thousand steps, which is fast enough. But most of that work isn't needed.

## Swap the first out-of-order pair

Look at what one swap does. It leaves everything before the pair alone, and the right digit moves into the left digit's place. So a swap makes the string smaller only when the left digit is larger than the right one. One look at the two digits tells us, with no string to build.

Now scan from the left. The first pair that is out of order and may be swapped is the one to swap. The picture below runs this on the same string. Watch the boxes of pairs: when the scan stops, the later ones are crossed out without being read.

<figure data-figure="first-drop"></figure>

Taking the first choice that helps and never going back is called a greedy approach.

### Why no later swap wins

Call the left digit's place `i`. Our swap puts a smaller digit there. A later swap leaves the larger digit at `i`, and everything before `i` is the same in both strings. So the first difference is at `i`, and ours wins. It doesn't matter how much a later pair would drop.

An earlier swap can't win either. The scan passed those pairs because swapping them is forbidden, changes nothing, or makes the string larger.

### When nothing should be swapped

Sometimes the scan reaches the end without a swap. Then the string is already the smallest we can reach.

Take `1000`. The 1 is larger than the 0 after it, but one is odd and one is even. The other pairs are two zeros, and swapping equal digits changes nothing. So the answer is `1000`.

### Where it goes wrong

Three slips are common:

- Forgetting the odd and even rule. On `7208` that swaps the 7 and the 2, which isn't allowed. The answer is `7028`.
- Carrying on after the swap. On `97531` the 9 keeps moving right, one swap after another, but only one is allowed. The answer is `79531`.
- Looking for the largest drop. On `3191` that swaps the 9 and the 1. Swapping the 3 and the 1 gives `1391`, which is smaller.

### Cost

The scan reads each pair at most once and does a fixed amount of work there. That is O(n) time. The space is O(n), for the list of digits we build the answer from.
