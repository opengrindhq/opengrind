You get a list of characters called `chars`. Return a new list that describes it run by run. A run is a stretch of equal characters next to each other, as long as it can be.

- A run of one character is copied as that character.
- A longer run is written as its character, then its length. Each digit of the length is its own character in the new list.

The runs keep their order. Upper and lower case letters are different characters.

<figure data-figure="question"></figure>

## Constraints

- `1 <= chars.length <= 2000`
- Each item of `chars` is one character: a letter, a digit, a symbol or a space.
