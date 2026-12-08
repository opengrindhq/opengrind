## Count up until a string is missing

Put the given strings in a set. Count from 0 upward, write each number as a string of n bits, and return the first one that is not in the set.

The list holds only n strings, so among the first n + 1 numbers at least one is missing. Each check hashes a string of length n, so the search costs O(n^2) time, and the set takes O(n^2) space. With n at most 16, that is tiny, so this is a sound answer in practice; the diagonal method is the one to aim for in an interview.

On the second example, `nums = ["101", "000", "010"]`: `000` is taken and `001` is not, so the answer is `001`.

## Flip the diagonal

Look at bit `i` of string `i`, for every `i`. Write the opposite bit at position `i` of the answer. The answer then differs from `nums[i]` at position `i`, for every `i`, so it matches none of the strings.

On the same example, the diagonal bits are `1`, `0`, `0`. Flipping each gives `011`, which is not in the list.

Only n bits are read and n bits are written: O(n) time and O(n) space.
