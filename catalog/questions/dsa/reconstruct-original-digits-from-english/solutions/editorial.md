## Settle one digit at a time

The words are mixed together, and most letters belong to several words. An `o` could come from zero, one, two or four. So one letter on its own rarely says which word it came from.

You could rebuild the words by trial. Pick a digit word, take its letters out of the pile, and carry on with the rest. If you get stuck, put the last word back and try another. That always finds the answer, but each word can be any of ten. The number of tries can grow about tenfold with every extra word.

Never putting a word back is faster, but in the wrong order it fails. The picture below takes words in order from zero, on the letters of nine and two.

<figure data-figure="took-one"></figure>

Finding a word's letters in the pile doesn't prove the word was written. We need a letter that proves it.

The letter `z` does. Only zero has it, and has it once, so there are as many zeros as there are `z`. In the same way, `w` settles two, `u` settles four, `x` settles six and `g` settles eight.

The other five digits have no letter to themselves. But look at `o` again. Once zero, two and four are settled, we know how many `o` they use. Every `o` left over must belong to the word one.

So **a letter settles a digit once every other word that has it is settled.** Where a letter sits never matters, only how many there are. Count the letters once, then settle the digits in an order where this always holds.

Step through the second example below. Before each sum, check that the blue letter appears only in green rows and in the purple one.

<figure data-figure="settle"></figure>

### Why it is correct

The string is made of whole digit words, so every copy of a letter came from one of the words that has it. Each letter we look up appears at most once in any word. Take out the copies used by the settled digits, and the copies left are exactly one for each time the digit we want was written.

The order makes this safe:

- zero, two, four, six and eight need nothing first;
- one needs zero, two and four;
- three needs eight, five needs four, and seven needs six;
- nine looks up `i`, so it needs five, six and eight. Five has to come before it.

Writing the digits from 0 to 9, each as often as its count, gives them already sorted.

### The trap

It is easy to settle one from `o` and forget the other words. On three zeros, `eoozorzrerez`, there are three `o`. That reads as three ones, and the answer comes out as `000111`. All three belong to the zeros, so the count for one is 3 − 3 = 0.

### Cost

Counting reads each of the `n` letters once. Settling ten digits takes the same few steps for any string, and the answer is shorter than the string. That is O(n) time. The counts are for a fixed set of letters and ten digits, so the extra space is O(1), apart from the answer itself.
