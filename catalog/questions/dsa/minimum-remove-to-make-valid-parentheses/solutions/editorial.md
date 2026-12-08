## Try every removal

Number the brackets, then try every set of them to remove. For each set, check whether the brackets left over are valid, and keep the valid result with the fewest removals. A string with m brackets has 2^m sets to try, so this is O(2^n · n) time for a string of length n, and O(n) space. It is correct, but it is only practical for short strings.

## Two passes

The first pass goes left to right and keeps a count of the open brackets that are still waiting for a closing bracket. A closing bracket that finds nothing waiting has nothing to match, so it is marked for removal.

When the pass ends, the count says how many opening brackets were never closed. The second pass goes right to left and marks that many opening brackets, starting from the rightmost one. Removing the rightmost ones leaves every opening bracket that is kept matched.

Walk through `a(b)c((d)`. The first pass marks nothing, and it ends with a count of 1: one opening bracket is never closed. The second pass starts at the end, reaches the `(` just before the `d`, and marks it. The result is `a(b)c(d)`.

Both passes read the string once, so the time is O(n). The marks and the output take O(n) space. Several strings can be correct when there is a choice of which opening bracket to remove, so the checker accepts any valid result that uses the fewest removals.
