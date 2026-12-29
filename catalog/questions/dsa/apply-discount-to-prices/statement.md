You are given a `sentence` and an integer `discount`. The sentence is a row of words with exactly one space between neighbours, and no space at the start or the end. Words use only lowercase letters, digits and dollar signs.

A word is a price when it is a dollar sign followed by one or more digits, and nothing else. So `$20` is a price, but `$`, `5$`, `$7x` and `$7$` are not.

Take `discount` percent off every price. Write each new price as a dollar sign, the dollars, a point, and exactly two digits for the cents, such as `$7.00`. Leave every other word as it is, and return the new sentence.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sentence.length <= 10^5`
- `0 <= discount <= 100`
- Every price is positive, has at most 10 digits, and has no leading zero.
