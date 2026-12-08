The vowels are a, e, i, o and u. Build a string of exactly `n` vowels in which every letter is allowed to come directly after the letter before it. The allowed next letters are:

- a may only be followed by e.
- e may only be followed by a or i.
- i may be followed by any vowel except i.
- o may only be followed by i or u.
- u may only be followed by a.

Count the strings that can be built this way. The count may be very large, so report it modulo 1000000007.

## Constraints

- `1 <= n <= 2 * 10^4`
