## Write out every atom

The weight is a plain sum, one number for each atom. But the string isn't a list of atoms. Some letters stand for several, and some characters are not atoms at all.

So write the formula out in full first. Read a letter, then look at the character after it. If that is a digit, it is the number of atoms. If it is a letter, or the formula has ended, there is one atom. Put that many weights in a list.

The picture below does this for methanol, `formula = "CH3OH"`. Watch the O: the character after it is a letter, so it gets one box.

<figure data-figure="every-atom"></figure>

It is correct, because every atom has exactly one box. The time is O(n) for `n` characters, since a letter and its digit make at most nine boxes. The list is the waste. A formula such as `O9O9O9` turns six characters into 27 boxes, so the list takes O(n) space.

## Scan the symbols once

Look at the boxes for H3: three equal numbers, added one after the other. **Atoms of one element all weigh the same, so the weight times the count adds them all at once.** Then there is nothing to store except the total.

Keep a position in the formula and repeat until it reaches the end:

1. Look up the weight of the letter at the position, and step past it.
2. Start the count at 1. If the next character is a digit, use it as the count and step past it too.
3. Add weight × count to the total.

The picture below runs this on the same formula. Each column is one element, and the bottom row is the total so far.

<figure data-figure="one-pass"></figure>

### Why it's correct

Every digit comes directly after a letter, so the letter's step uses it up. The next step therefore always starts on a letter. Each character is used once, and each element adds the weight of exactly its own atoms.

An element may come back later, as H does in methanol. That needs no extra care: the second H is added to the total like any other.

The trap is the missing digit. If you add weight only when a digit follows, `formula = "C"` returns 0, and the answer is 12. Starting the count at 1 covers that case before we look at the next character.

The last letter needs care as well. There may be no next character, so check that the position is still inside the formula before reading it. In Python, `formula = "C"` stops with an error without that check.

### Cost

Each character is read a fixed number of times, so this is O(n) time. We store three weights and a few numbers, however long the formula is. That is O(1) space.
