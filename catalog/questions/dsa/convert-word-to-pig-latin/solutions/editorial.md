## Move one letter at a time

The rule is short, but three things can get in its way. Punctuation must not move, capitals still count, and some words have no vowel.

Deal with the punctuation first. Only the letters take part, so find where they begin and where they end. The picture below does this on the fourth example. `start` stops on the first letter, and `end` stops just past the last one.

<figure data-figure="set-aside"></figure>

Now follow the rule word for word. Look at the front letter. If it is not a vowel, move it to the end and look again.

When a vowel is in front, stop. Add "way" if nothing moved and "ay" if something did. The picture below shows each move.

<figure data-figure="one-by-one"></figure>

Count the moves as well. In "rhythm" no vowel ever reaches the front, so a loop that waits for one never ends. After every letter has moved once, stop.

### Cost

Each move writes the whole string again to shift one letter. With `n` letters there can be `n` moves, so this is O(n²) time. The string takes O(n) space. Fifty letters are no trouble, but most of that copying is wasted.

## Move the leading letters to the end

Look at where the moved letters finish. They sit together after the rest, in the order they started in. So they can move as one piece, and we only need to know how many there are.

That number is the position of the first vowel. Read the letters from the left and stop there. Then cut the word at that place and join the two pieces the other way round.

In the picture below, watch the letters turn blue while nothing moves. One join at the end does all the work.

<figure data-figure="scan"></figure>

### When the first letter is a vowel

Then the scan stops at once. `i` stays at 0 and the blue piece is empty, so the same join leaves the letters alone. Only the ending differs: "way" when `i` is 0, and "ay" otherwise. That is how "Eat" becomes "Eatway".

### When there is no vowel

Then `i` runs past the last letter, and every letter is in the blue piece. The other piece is empty, so the order stays the same. Check that `i` is still inside the word before you read a letter.

<figure data-figure="no-vowel"></figure>

### Why it's correct

The scan stops at the first vowel it meets, so every letter before it is not a vowel. Those are exactly the letters the rule moves. The join keeps each piece in its own order, and it never touches the characters outside `start` and `end`.

The common slip is a vowel test that knows only small letters. On "Apple" it reads past the A and carries on to the e, as the picture below shows.

<figure data-figure="missed-capital"></figure>

Compare a lowercase copy of the letter, and leave the word alone. If you lowercase the whole word first, "Hello" becomes "ellohay" and loses its capital.

### Cost

Finding the two ends reads each character at most once, and the scan reads each letter at most once. The join copies each character a fixed number of times. That is O(n) time, and O(n) space for the pieces and the answer.
