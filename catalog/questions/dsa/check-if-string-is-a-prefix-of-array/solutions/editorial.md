## Walk the words along the target

You don't know how many words make the target. It could be the first word alone, the first two, or all of them.

The direct way is to try every count. Join the first word and compare it with `s`. Then join the first two words and compare, then the first three, and so on. This is correct, but it reads the same letters again and again. Take a target of 100 letters `a` and 100 words that are each `a`. The joined strings have 1, 2, 3, up to 100 letters. That is 5,050 letters to join and compare, for a target of only 100.

The waste is in the front. If the first two words already agreed with the target, joining a third word doesn't change them. Only the new word needs checking.

And there is only one position to check it at. The words are joined in order with no gap, so each word must start exactly where the one before it stopped. Keep that position in one variable, `pos`, starting at 0. For each word:

- If the target doesn't have the whole word at `pos`, answer `false`.
- If it does, add the word's length to `pos`.
- If `pos` is now the length of the target, answer `true`.

The picture below walks the first example. The blue box is `pos`. Watch the words go down like stairs, with no gap and no overlap.

<figure data-figure="walk"></figure>

### The target must end where a word ends

It is tempting to join all the words and ask whether the result starts with `s`. That accepts a target that stops inside a word. The third example shows why it is wrong: `ab` is the start of `abc`, but no count of whole words gives `ab`.

<figure data-figure="cut-word"></figure>

The opposite mistake is to ask whether all the words joined equal `s`. That refuses the first example, where `tin` is left over.

### Every word up to the end must agree

Checking only the first word is not enough either. The picture below has the target `abcd` and the words `ab` and `cx`.

<figure data-figure="second-word"></figure>

### When the words run out

The list may end before the target does, as with `s = "abc"` and `words = ["ab"]`. Every word agrees, but `pos` stops at 2 and never reaches 3. The loop ends, and the answer is `false`.

### Why it's correct

After each word that agrees, the first `pos` letters of `s` are exactly the words so far, joined. So when `pos` reaches the end, those words make the whole target, and before that they are too short. When a word doesn't agree, no larger count can work, because every larger count includes that word at the same position.

### Cost

Each letter of a word is compared at most once, so the time is O(total length of the words). The walk also never compares more letters than `s` has, because a word too long for the space left is refused.

The space is O(1): `pos` is the only thing we keep. The comparison is done in place, without cutting a piece out of `s`.
