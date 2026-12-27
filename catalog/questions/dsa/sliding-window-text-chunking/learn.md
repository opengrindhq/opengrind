## Pattern

A window of fixed length that moves along the text by a fixed stride.

## Key insight

Every chunk starts `size - overlap` places after the one before. Stop when a chunk reaches the end of the text, because another chunk could only repeat letters.

## Questions that lead there

1. Show `question`. Which letters are in two chunks?
2. The first chunk is `playg`. Which letters must the second chunk begin with, and where is the first of them in the text?
3. How far is that from the start of the first chunk? Say it with size and overlap.
4. Does that distance change for the third chunk?
5. Show `walk` and step through the first two chunks. What do the orange letters tell you?
6. Before the last step: the start is 6 and the size is 5. What happens when the text has only 10 letters?
7. After `ound`, is any letter left without a chunk? What would you check in code to know that?
8. What if the loop asked whether the next start is inside the text? Show `one-too-many`, then step through it.
9. For which overlap would that loop still be right, and why?
10. In how many chunks can one letter be? What does that say about the total work?

## Traps

- **Going on while the start is inside the text.** Ask: "Once a chunk has reached the end, what could the next one add?" Let them run `example-4`, then `overlap-half`.
- **Stopping only when a chunk goes past the end.** Ask what happens when it ends exactly on the last letter. Let them run `exact-fit`, where an empty chunk appears.
- **Moving by the overlap.** On the first example the overlap and the stride are both 2, so the mistake doesn't show. Let them run `example-4`.
- **Dropping the short last chunk.** Ask where the last letters went. Let them run `no-overlap-odd`.
- **Listing the starts up to the length minus the overlap.** Ask what that list holds when the text is as short as the overlap. Let them run `short-text-trap`.
- **Returning one empty chunk for an empty text.** Let them run `empty-text`.

## Prerequisites

- Taking a piece of a string by its start and end, where the end is not included.
- A loop that leaves from the middle.
