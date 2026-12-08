## Pattern

Read the shape first, then check the pieces. The separator tells you which address type to test, and the count of pieces tells you whether the shape fits.

## Key insight

Only the separators decide which rules apply. A dot means IPv4 and a colon means IPv6, and a string with four dot parts or eight colon parts is the only one that can match. Each piece is then a small, separate check: a number range with no leading zeros, or a short run of hex digits. Any failure means the answer is `"Neither"`.

## Questions that lead there

1. What must be true of the number of parts for each address type?
2. If you cut a string on dots, what do you get for `"1.2.3.4."`? Which rule does that break?
3. For an IPv4 part, what does a leading zero do to the number it spells?
4. Which characters count as hex digits, and does the case of a letter matter?
5. Can a string be both an IPv4 and an IPv6 address? What settles it?

## Traps

- **Leading zeros allowed.** A part like `"00"` looks like a number. Let them run `leading-zero-trap`.
- **Letters that are not hex.** A group only needs the right length, but its characters matter too. Let them run `bad-hex-trap`.
- **Trailing separator.** Splitting a string that ends with a dot can drop the empty last part. Ask what the string should count as. Let them run `trailing-dot`.

## Prerequisites

- Splitting strings on a separator.
- Checking characters and number ranges one at a time.
