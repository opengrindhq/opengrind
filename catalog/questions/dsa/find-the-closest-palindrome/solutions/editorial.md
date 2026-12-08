## Walk outward from the number

Check the numbers just below and just above the input, one distance at a time. At distance 1, try `x - 1` and then `x + 1`. At distance 2, try `x - 2` and `x + 2`. The first palindrome found is the closest, and trying the smaller number first at each distance handles ties.

This is correct, but the distance can be huge. For an 18-digit input, the nearest palindrome can be about a billion away, so the walk takes about a billion steps. That is far too slow.

## Mirror the left half and add two edge palindromes

The closest palindrome is almost always built from the left half of the digits. Take the first `half = ⌈L / 2⌉` digits, where `L` is the length. Mirror that half onto the right side to get a palindrome of length `L`. The mirror may land on the input, or it may land on the wrong side of it, so also try the half minus one and the half plus one.

Two more candidates cover powers of ten, where the mirror can fail:

- The all-nines number one digit shorter, `10^(L-1) - 1`. This is the closest below a number like `1000`.
- The one-with-zeros number one digit longer, `10^L + 1`. This is the closest above a number like `99`.

Drop the input itself, then choose the candidate with the smallest difference. On a tie, take the smaller number.

On the first example, `n = "99"`, the length is 2 and the left half is `9`. The mirrors are `88` (from `8`), `99` (from `9`, which is the input and is dropped), and nothing from `10`, because that has the wrong length. The two edge palindromes are `9` and `101`. The closest is `101`, which is 2 away. `88` is 11 away. The answer is `101`.

There are at most five candidates, each built in O(L) time, so the work is O(L) time and O(L) space.

Use 64-bit integers in languages that have them, since the answer can be `10^18 + 1`. In JavaScript, use `BigInt`.
