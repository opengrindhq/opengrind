## Walk every palindrome cut

A word can have many good ways to cut it, and we need all of them. The hard part is to reach every one without building all the bad ones too.

The simplest plan is to make every cut and test it afterwards. A word of `n` letters has `n - 1` gaps, and each gap is cut or not. That gives 2ⁿ⁻¹ ways, or 32,768 for 16 letters. Many of them start with a bad piece, yet we would build each one in full.

So build a cut one piece at a time, and check each piece before going on. If the first piece is not a palindrome, no way that starts with it can be good. Drop it, and all those ways go with it.

If it is a palindrome, take it. What is left is the same question on a shorter word. So `walk(start)` does one job: try every piece that starts at `start`, shortest first. For each palindrome, it adds the piece to `current`, walks on from the piece's end, then takes the piece back out. When `start` reaches the end of the word, `current` is a complete cut, and we save it.

Trying a choice, following it, then undoing it is called backtracking. The picture below runs it on `aba`. Watch the bottom row, which holds every way to cut the word. Each one ends up green or crossed out.

<figure data-figure="every-cut"></figure>

### Why nothing is missed

Every good way has some first piece, and that piece is a palindrome. The walk tries every palindrome at the front, so it takes that one. The same holds for the next piece, and so on to the end. No way is saved twice, because two different ways differ at some piece, and there the walk takes different branches.

Three slips break it:

- **Taking only the longest palindrome.** On `abba`, that takes the whole word and stops, with one way. The answer has three, because `a` can also come first.
- **Checking only the two ends of a piece.** In `abca` both ends are `a`, but the word backwards is `acba`. Its only good way is one letter per piece.
- **Saving `current` itself, not a copy.** There is one list, and it keeps changing. By the end it is empty, so in Python, Java or JavaScript every saved cut is empty too.

### Cost

The worst word repeats one letter, so every piece is a palindrome. The walk then tries 2ⁿ - 1 pieces, and checking one reads at most `n` letters. Saving the 2ⁿ⁻¹ cuts copies at most `n` pieces each. So the time is O(n × 2ⁿ).

No method can avoid that growth for such a word, because the answer itself holds 2ⁿ⁻¹ cuts. A word with few palindromes takes far less.

The space is O(n) besides the answer. The walk is at most `n + 1` calls deep, and the pieces in `current` hold at most `n` letters in all.
