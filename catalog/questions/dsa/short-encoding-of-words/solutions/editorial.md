## Remove every ending from a set of words

Each word needs a readable spot, and a spot costs the word's letters plus one for the `#` marker. The trick is that a word can share its spot with a longer word when it is that word's ending. Reading forward from the right place in `cat#` gives `at`, so `at` needs no extra characters.

So the job is to find the words that are not an ending of any other word, and add up their costs. Put every word in a set first, which drops repeats. Then, for each word, remove each of its shorter endings from the set. What is left is exactly the words that need their own spot.

Walk through the first example, `["cat", "at", "dog"]`. The set starts as `cat`, `at`, `dog`. Looking at `cat` removes its endings `at` and `t`. Looking at `at` removes `t`, which is already gone. Looking at `dog` removes `og` and `g`, which are not in the set. Two words are left, `cat` and `dog`, each costing 3 + 1 = 4. The answer is 8.

Complexity: with n words of at most L letters, each word has up to L endings, and each ending is copied and hashed in up to L characters. That is O(n L^2) time and O(n L) space. Since L is at most 7 here, this is fast.
