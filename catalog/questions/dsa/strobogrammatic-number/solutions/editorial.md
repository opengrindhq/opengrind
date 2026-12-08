## Pair digits from both ends

Turning the number a half turn does two things at once: it reverses the order of the digits, and it turns each digit into its partner. So the turned number matches `num` exactly when each digit, paired with the digit at the opposite end, is the partner of that digit.

Set one pointer at the first digit and one at the last. Check that the first digit turns into the last. Then move both pointers inward and repeat. A digit that is left alone in the middle of an odd-length number must turn into itself, so the check runs until the pointers cross or meet.

The digits that turn are `0` into `0`, `1` into `1`, `8` into `8`, `6` into `9`, and `9` into `6`. Any other digit fails at once.

This takes one pass over the string, so time is O(n) and space is O(1).

Walkthrough with example 2: `num` is `818`. The pointers start at the first and last digits, 8 and 8. The 8 turns into 8, which matches, so the pointers move in. Now both point at the middle digit, 1. A 1 turns into 1, which matches. The pointers cross, so the answer is `true`.
