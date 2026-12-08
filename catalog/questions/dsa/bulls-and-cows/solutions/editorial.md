## Pair each guess digit with a free secret digit

Set the bulls aside: a position where the two digits match is a bull and cannot be a cow. For every other guess position, look through the secret for a digit that is equal, not a bull, and not already used. Use that secret position and count one cow. Any pairing of equal digits gives the same number of cows, so the first match found is fine.

This is correct, but for each guess digit it may scan the whole secret, which gives O(n²) time and O(n) space. At 1000 digits that is a million small checks, so it is fast enough at these limits.

## Count the leftover digits per string

Walk the two strings together. A matching position adds one bull. Any other position adds one to the count of the secret's digit and one to the count of the guess's digit. The cows are, for each digit, the smaller of its two counts: that many pairs can really be made. Keep ten counters for the digits 0 to 9, so the space is constant. The time is O(n).

Take the secret `2213` against the guess `2131`. Position 0 is a bull, so there is one bull. The leftover secret digits are 2, 1 and 3, and the leftover guess digits are 1, 3 and 1. Digit 1 has one leftover in the secret and two in the guess, so one cow. Digit 3 has one on each side, so one cow. Digit 2 has no partner. The hint is `1A2B`.
