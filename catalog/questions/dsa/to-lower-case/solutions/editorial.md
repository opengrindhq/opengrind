## Change only the capital letters

Changing `M` to `m` is easy to do by eye. The code needs a rule for it, and the rule must leave spaces, digits and punctuation alone.

### The simple way

Write out all 26 pairs: `A` and `a`, `B` and `b`, and so on. For each character, look through the pairs. If it is a capital, write its partner. If it is in no pair, copy it.

This is correct. It takes up to 26 comparisons for each character, so at most 2,600 for 100 characters. That is still fast. The weak point is the list: 26 pairs to type, and one slip breaks a letter.

### Let the codes do it

A computer stores every character as a number, its **code**. The picture below lays out the codes of the letters. Watch what happens when each small letter sits under its capital.

<figure data-figure="two-lines"></figure>

So the whole list of pairs becomes one check and one addition. **If the code is from 65 to 90, add 32. Otherwise, copy the character.** The speed is much the same. What we save is the list.

The picture below runs this on ``@AZ[`az{``. This string holds the first and last letter of each kind, and the characters just outside them. Watch which ones fall under the brace.

<figure data-figure="edges"></figure>

### Why it's correct

Codes 65 to 90 belong to the 26 capital letters and to nothing else. So the check picks every capital, and only capitals. Adding 32 then gives the right partner, because both kinds of letter come in the same order.

Everything else is copied. A space has code 32 and the digits have codes 48 to 57, all less than 65. The small letters start at 97, more than 90. Punctuation sits in the places left over.

### Mistakes to avoid

**Stopping before `Z`.** Writing `code < 90` in place of `code <= 90` leaves `Z` as a capital. A string without a `Z` never shows it. The test `boundaries`, the string above, does.

**Turning on 32 in every character.** There is a short trick, `code | 32`. In binary, a number is a sum of 1, 2, 4, 8, 16, 32 and 64, each in the sum or not. The trick puts 32 in the sum if it is missing. A capital's code lacks it, so this adds 32. A small letter's code already has it, so nothing changes. That looks as if no check is needed.

<figure data-figure="every-code"></figure>

It fails because six other characters, such as `@` and `[`, have codes from 64 to 95, like the capitals. Their sums lack 32 too. The trick is fine for letters, but only after the check from 65 to 90.

### Cost

Each of the `n` characters is read once, with one check and at most one addition. That is O(n) time. The new string holds `n` characters, so it is O(n) space.
