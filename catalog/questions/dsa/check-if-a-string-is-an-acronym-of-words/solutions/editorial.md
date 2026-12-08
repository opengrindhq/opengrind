## Compare the first letters in step

An acronym has one letter for each word, so the target must be exactly as long as the list. If the lengths differ, the answer is no.

If the lengths match, pair each word with the letter at the same position in the target. Each pair must match: the word's first letter must equal that letter. If every pair matches, the answer is yes. The first pair that doesn't match settles it as no.

Each word is looked at once, and only its first letter is read. That is O(n) time, where n is the number of words, and O(1) extra space.

Checking that every letter of the target appears somewhere in the words is not enough. The order and the count matter, and that check ignores both.

## Walk through an example

Take `words = ["quiet", "rain", "on", "tin"]` and `s = "qrot"`. The lengths match: four words, four letters. Pair them up:

| Word | First letter | Target letter | Match? |
|---|---|---|---|
| quiet | q | q | yes |
| rain | r | r | yes |
| on | o | o | yes |
| tin | t | t | yes |

Every pair matches, so the answer is `true`. The check takes four steps, one per word.
