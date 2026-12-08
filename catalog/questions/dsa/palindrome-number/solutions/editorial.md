## Compare with the reversed text

Turn the number into text, reverse the text, and compare. A negative number fails at once, because its minus sign moves to the end. This is simple and correct. It takes O(log n) time and O(log n) space, one for each digit.

The follow-up asks for a version without text, so the next approach works on the digits themselves.

## Reverse half of the digits

Two quick rules first. A negative number is not a palindrome. A number ending in zero is not one either, unless it is zero, because its first digit cannot be zero.

Otherwise, take digits off the end of `x` and add them to a new number `half`, one at a time. Stop when `half` is at least what is left of `x`. Now the two halves meet in the middle. The number is a palindrome if `x` equals `half`, or equals `half` divided by ten. The second case drops the middle digit of an odd-length number.

On the example `x = 1221`:

| Step | `x` | `half` |
|---|---|---|
| start | 1221 | 0 |
| 1 | 122 | 1 |
| 2 | 12 | 12 |

Now `half` (12) is not below `x` (12), so stop. `x` equals `half`, so the answer is true.

Each step removes one digit, so the loop runs about half the number of digits: O(log n) time. It keeps two numbers, so O(1) space.
