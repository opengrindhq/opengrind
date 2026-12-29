## Put each letter in front

We read a word from its first letter to its last. The reversed word needs them the other way round: the last letter first. So when we read a letter, we can't yet write it in its final place.

One way out is to keep putting each new letter at the front. It then stands before every letter read earlier, which is just what reversing asks for.

The picture below builds two words this way. Watch the orange cells: each is a letter that had to move to make room.

<figure data-figure="front-moves"></figure>

The answer is right, because each letter lands before all the letters read earlier. The cost is in the moving. The four letters of `Blue` cause 0, 1, 2 and 3 moves, which is 6 in all. A word of 10,000 letters causes about 50 million.

For a word of `n` letters that is O(n²) time. The word being built takes O(n) space, for the longest word. Small words hide the cost, but we can do better by never moving a letter once it is written.

## Push every letter, then take them back off

What if we wait? Read the whole word first, and write nothing. After that, the letter we read last is the one we need first. The one read before it comes next, and so on.

So we always want the newest letter that isn't written yet. That is what a stack gives. A stack is a pile where you add on top, called a push, and take from the top, called a pop.

For each word, push its letters in order. Then pop until the stack is empty, adding each letter to the end of the answer.

The picture below runs this on the same two words. Watch the top of the stack once a word is over: it is always the next letter to write.

<figure data-figure="stack-walk"></figure>

### Why it is correct

A letter goes on top of all the letters before it in the word. So it comes off before any of them. That holds for every pair of letters, so the whole order is turned round. We stop only when the stack is empty, so no letter is lost.

### Where it goes wrong

The stop is easy to get wrong. The picture below shows a version that works out a number of pops first, and rounds it down to an even one. On `abc` it returns `cb`.

<figure data-figure="left-behind"></figure>

The letter left at the bottom is the word's first. Popping while the stack has letters needs no count, so it works for odd and even lengths.

Each word also needs a fresh output. Keep the old one, and the second answer in `["sort", "list"]` becomes `trostsil`.

### Cost

Each letter is pushed once and popped once. Adding a letter at the end moves nothing. So the time is O(total length of the words).

The stack holds one word at a time, so the extra space is O(longest word), besides the list we return.
