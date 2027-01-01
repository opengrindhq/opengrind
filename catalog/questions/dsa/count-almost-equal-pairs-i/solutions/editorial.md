## Try the swaps for every pair

Whether two numbers are almost equal doesn't show on their faces. 31 and 130 don't even have the same number of digits, yet one swap in 130 gives 031, which is 31.

So start with a single pair and try everything. Make every value one swap can give from the first number. Do the same for the second. The pair counts when the numbers are equal already, or when either one turns up among the other's results.

The picture below does this for every pair of 31, 130, 103 and 31. The triangle has one cell for each pair. Watch the two rows at the bottom: they name the numbers we had to swap.

<figure data-figure="every-pair"></figure>

Both sides matter. No swap in 31 can make 130, because a swap never adds a digit. Only 130 can lose one, by moving a zero to the front.

This is correct, because every pair and every swap is tried. But each number is swapped again for every partner. Swapping each of these four numbers once takes 8 swaps, but the run made 24. With `n` numbers of `d` digits, a number has about `d²/2` swaps, and each one writes out `d` digits. That gives O(n² · d³) time and O(d²) space.

## Make each number's swaps once

What one swap makes from 130 doesn't depend on its partner. It is always 310, 31 or 103.

So give each number one list of results, before looking at any pair. Put the number itself on its list too, since equal numbers need no swap. The picture below makes the lists for the same four numbers.

<figure data-figure="make-lists"></figure>

Store each result as a number, not as text. Then 031 becomes 31 without any special rule for leading zeros.

Now go through the pairs. For numbers `x` and `y`, look for `y` on the list of `x`, and for `x` on the list of `y`. The picture below settles the same six pairs, and this time nothing is swapped.

<figure data-figure="look-up"></figure>

In code, each list is a hash set, so one lookup takes constant time on average.

### Why it's correct

A list holds exactly the values its number can reach with at most one swap. So a pair is almost equal exactly when one number is on the other's list. We join the two lookups with "or", so a pair found from both sides still counts once.

Three near-misses fail:

- **Looking on one list only.** With 6 then 60, the list of 6 holds only 6. The pair is found from the side of 60.
- **Comparing sorted digits.** 1234 and 2143 use the same digits, but need two swaps.
- **Asking whether the two lists share a value.** 1234 and 2143 both reach 1243. That is one swap in each number, which makes two.

### Cost

Making the lists takes O(n · d³) time: about `d²/2` swaps for each number, and `d` digits written for each. Checking the pairs takes O(n²) time. The lists need O(n · d²) space.

A number here has at most 7 digits, so at most 21 swaps. For 100 numbers that is at most 2,100 swaps and 4,950 pairs to check.
