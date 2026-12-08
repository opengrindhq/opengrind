Given a list of characters `chars`, produce a new list that describes it run by run. A run is a stretch of neighbouring characters that are all equal.

- A run of one character is copied as that character.
- A longer run is written as its character, followed by its length in decimal, one output character for each digit.

Return the new list. The runs keep their original order.

## Constraints

- `1 <= chars.length <= 2000`
- Each element of `chars` is a single character: a letter, a digit, a symbol or a space.
