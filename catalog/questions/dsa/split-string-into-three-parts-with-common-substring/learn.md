## Pattern

Counting occurrences to answer a yes or no question, with an early exit as soon as the count is enough.

## Key insight

The piece that sits inside the other two must show up three separate times in the string: once as itself, once inside one of the other pieces, and once inside the third piece. A single letter is always enough to carry that, so the question reduces to whether any letter shows up that often.

## Questions that lead there

1. Write the brute force for three pieces. How many cuts are there for 100,000 letters?
2. Which piece is the hardest to fit inside two others? Start with the middle piece.
3. Could that middle piece be a single letter? What happens to its copies then?
4. How many copies of that letter do you need: two, or more?
5. If a letter appears three times, where can you cut?
6. So what property of the whole string decides the answer?

## Traps

- **Two copies are enough.** Ask: where would the shared piece's letter sit on its other side? Let them run `abab-pairs`.
- **The copies must touch.** Ask whether the three copies of a letter need to be next to each other. Let them run `abaca-spread`.

## Prerequisites

- Reading a string one character at a time.
- Substring checks, and how a cut splits a string into three pieces.
