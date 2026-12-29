## Rebuild the sentence at every price

Changing one price is easy. Putting it back is the awkward part: the new price is often longer than the old one, so it won't fit in the same place.

The direct way is to cut the sentence in three. Keep the front, write the new price, and add the back. Then go on from just after the new price. For now, take the new price itself as given. The next part works it out.

The picture below does this for the three prices of the fourth example. Watch how much orange text is copied to put in a little green.

<figure data-figure="copy-again"></figure>

The answer is right, because each price is replaced exactly where it stands. The cost is the trouble. A sentence of 100,000 characters can hold about 33,000 prices, and each one copies the whole sentence. That is billions of characters written. The time is O(n²), and the space is O(n) for the copies.

## Cents arithmetic

### One price

A dollar is 100 cents. Take 65 percent off, and every dollar keeps exactly 35 cents. So a price of 3 dollars keeps 3 × 35 = 105 cents.

That is the insight: **price × (100 − discount) is the new price in cents, and it is always a whole number.** Nothing is ever rounded.

To write it, divide by 100. The quotient is the dollars, and the remainder is the cents. The remainder may be a single digit, so pad it to two: 5 cents is written `05`.

The picture below works out each price of the example. Blue is the dollars and orange is the cents.

<figure data-figure="one-price"></figure>

### The whole sentence

Now avoid the copying. Split the sentence at its spaces, and each word can be handled alone. Replace a price in the list of words, and leave the other words where they are. Join the list once, at the end.

A word is a price when it starts with a dollar sign and everything after that is digits. There must be at least one digit, or a lone `$` would pass.

The picture below checks the words one at a time. Watch which character rules a word out.

<figure data-figure="in-one-pass"></figure>

### Why it's correct

Every word is checked once, against the full rule. Its new text goes back into its own place, so the order can't change. The words are joined with single spaces, just as they were separated.

A near miss is to replace the price's text everywhere in the sentence. On `$7$ $7` with 10 percent off, that also changes the `$7` inside `$7$`. The first word is not a price, so it must stay.

Another is to use floating-point numbers and cut off what follows the cents. Such numbers can't hold most fractions exactly. With 33 percent off, `$12` can come out as `$8.03` instead of `$8.04`.

### Cost

Each character is read a few times and written once, so the time is O(n). The list of words and the answer take O(n) space. A price has at most 10 digits, so its cents fit easily in a 64-bit integer. They don't fit in a 32-bit one.
