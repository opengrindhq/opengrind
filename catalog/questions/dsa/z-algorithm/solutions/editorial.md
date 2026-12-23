## Compare at every start

The pattern can start at any position, and two occurrences can share letters. So we can't skip a start just because a match covers it.

The simplest way is to try every start. Lay the pattern there and read it letter by letter, until one differs or all of them match. Count the starts where all match.

The picture below looks for `aaab` in `aaaabaa`. Watch the columns: each column is one letter of the text.

<figure data-figure="every-start"></figure>

This is correct, because every start is checked on its own. But it reads the same text letters again for each start. With `n` letters of text and `m` of pattern, that is O(n × m) time and O(1) space. For 10,000 letters `a` and a pattern of 5,000, it takes 25 million comparisons.

## Z-function on pattern plus text

The first check already read the text letters that the next checks need. Those letters matched the pattern, so the pattern itself can tell us what they are.

### What to store

Join the pattern, a `#` and the text into one string, `s`. For each position, store how many letters from there match the front of `s`. This list is called the Z-array, and the method that fills it is the Z-function.

The front of `s` is the pattern. So the pattern starts wherever a text position has a number as long as the pattern.

<figure data-figure="read-off"></figure>

### How to fill it fast

Go from left to right. Keep the match found so far that reaches furthest right, and call it the box. The code stores where it starts, `left`, and the first position after it, `right`.

The letters in the box are a copy of the front of `s`. So a position inside the box has a twin near the front, at `i - left`. We already know the twin's number.

- **It ends before the box does.** The same match and the same miss happen here. Copy the number.
- **It reaches the end of the box or beyond.** Only the letters inside the box are sure. Start with those, then read on past the box.

A position outside the box has no twin, so read from the front. The picture below fills every number. Blue letters are known from the twin, and green ones are read and agree.

<figure data-figure="fill"></figure>

In the first picture, three letters of the text turned green two or three times. Here each text letter turns green once.

### Why it is right

A number is copied only for letters inside the box, and those equal the front exactly. Everything past the box is read. So no number is a guess.

The cap at the box's end matters. Look at position 2 in the picture, inside the pattern. Its twin has 2, but only one letter is left in the box. Copy the 2 and the number is wrong, because the next letter is `b`, not `a`.

Overlaps need no extra care, because every position gets its own number. Jumping ahead by the pattern's length after a match would lose some. On text `aaaaaaa` with pattern `aaa`, that finds 2 of the 5.

The `#` is in neither string, so no match can run past the pattern's length.

### Cost

Each read ends in one of two ways. If the letter agrees, the end of the box moves right, and it never moves back. If it differs, that position is finished. So there are at most two reads per position: O(n + m) time. The joined string and its numbers take O(n + m) space.
