## Compare every pair

Take each number `x` from `arr1` and each number `y` from `arr2`. Compare their digits from the left until they differ, and keep the longest run seen. This is correct, and it is simple. But with 50,000 numbers in each list there are 2.5 billion pairs to check. Each check is short, but the total is still O(n · m · d) time, where d is at most nine digits, and O(1) space.

## Store the prefixes of arr1, then look up each arr2 number

A common prefix of `x` and `y` is a prefix of `x`. So instead of comparing pairs, store every prefix of every number in `arr1` in one hash set. Each number has at most nine prefixes, so the set is small enough.

Then take each `y` from `arr2`. Try its prefixes from the longest to the shortest. The first one found in the set is the longest prefix that `y` shares with any number in `arr1`. Keep the best length over all of `arr2`.

Walk-through on `arr1 = [12, 345]`, `arr2 = [1299, 3456]`. The prefixes of 12 are 12 and 1. The prefixes of 345 are 345, 34 and 3. The set holds {1, 12, 3, 34, 345}. For 1299, the 4-digit and 3-digit prefixes are not in the set, but the 2-digit prefix 12 is, so the best is 2. For 3456, the 4-digit prefix 3456 is not in the set, but the 3-digit prefix 345 is, so the best becomes 3. The answer is 3.

Building the set takes O(n · d) time. Checking each arr2 number takes at most d lookups, so O(m · d). With d at most nine, that is O(n + m) time and O(n) space for the set.
