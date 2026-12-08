You are given a `sentence` and a whole-number `discount` from 0 to 100.

The sentence is a row of words. Neighbouring words are separated by exactly one space, and the sentence has no space at the start or the end. Every word uses only lowercase letters, digits and the dollar sign.

A word is a price when it starts with a dollar sign and everything after that dollar sign is digits, with at least one digit. A dollar sign alone is not a price, and neither is a word with a dollar sign anywhere other than the start. Every price is positive, has at most 10 digits, and has no leading zero after the dollar sign.

Take `discount` percent off every price. Write each new price as a dollar sign, the whole dollars, a point, and exactly two digits for the cents. Leave every other word exactly as it is.

Return the new sentence.

## Constraints

- `1 <= sentence.length <= 10^5`
- `0 <= discount <= 100`
