## Check every pair

Join each ordered pair of different words and test whether the result reads the same both ways. This is correct, but with 5,000 words there are about 25 million pairs, each needing a join and a check of up to 600 letters. That is O(n² · m) time for n words of length at most m.

## Cut each word and look up the other half

Say `A + B` is a palindrome. If A is at least as long as B, then A splits as `X + Y`, where `Y` is a palindrome (possibly empty) and `B` is `X` reversed. If A is shorter, B splits as `X + Y`, where `X` is a palindrome (possibly empty) and `A` is `Y` reversed.

So for each word, try every cut into a left and a right part, including the cuts at both ends. If the right part is a palindrome, the partner that goes after this word is the left part reversed. If the left part is a palindrome, the partner that goes before this word is the right part reversed. Find the partner in a map from words to positions, and skip a match that is the word itself. The same pair can be found from both of its words, so keep each pair once.

Each word has up to m + 1 cuts. Each cut costs O(m) to slice and check, so the total is O(n · m²) time. The map takes O(n · m) space.

Walk through `["ab", "ba", "c"]`. For `ab`, the cut after both letters leaves an empty right part, which is a palindrome. The left part reversed is `ba`, at position 1, so the pair `(0, 1)` is found. The cut at the start leaves an empty left part, which is a palindrome. The right part reversed is `ba` again, which goes before `ab`, so the pair `(1, 0)` is found. For `ba` the same two cuts find `(1, 0)` and `(0, 1)` again, and keeping each pair once leaves two. For `c` the only match is `c` itself, which is skipped.
