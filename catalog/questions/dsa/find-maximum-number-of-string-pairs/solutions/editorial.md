## Compare every two words

A word and its partner can stand anywhere in the list, with other words between them. The direct way is to try every two words. Write the later one backwards and compare it with the earlier one.

"The most pairs" sounds as if you must choose well, but there is nothing to choose. A word's only possible partner is its reverse, the same word written backwards. No word appears twice, so that partner is in the list at most once. Making one pair never uses up a word that another pair needs, so we can count every pair we meet.

The picture below tries every two words of the first example. Watch how much one comparison settles: a single cell.

<figure data-figure="every-two"></figure>

### Cost

With `n` words there are about n²/2 comparisons, so the time is O(n²). For 50 words that is 1,225 comparisons, which is quick. It needs only a counter, so the extra space is O(1).

## One look for each word

Comparing asks the same question of every earlier word: "are you my reverse?" But each word already knows the one word it needs. So keep the earlier words that have no partner yet in a hash set, a collection that finds an item in one look on average.

Take the words in order, and look for each word's reverse in the set:

- **It is waiting.** The two words make a pair. Take the reverse out of the set.
- **It isn't.** The word joins the set and waits.

The picture below runs this on the same words. Watch the grid: one look settles a whole column.

<figure data-figure="one-pass"></figure>

### Why it's correct

Take any two words that form a pair. When the later one looks, the earlier one is waiting, because nothing else could have taken it. So every pair is found, and only the later word finds it.

A palindrome, a word such as `yy` that reads the same both ways, is its own reverse. It looks before it joins the set, so it can't find itself. If it joined first, `["zz", "ab"]` would give 1 instead of 0.

Taking the partner out keeps the set to words that are really waiting. The answer here would be the same without it, since no word appears twice. If words could repeat, it would matter: `ox, xo, xo` has one pair, not two.

### Mistakes that look right

Counting every word whose reverse is in the list seems to do the same job. The picture below runs it on the same words.

<figure data-figure="both-counted"></figure>

It counts both words of a pair, and it lets a palindrome find itself. Even `["ab", "ba"]` gives 2 instead of 1.

Halving the number of words that aren't palindromes fails too, because many words have no partner. For `["ab", "cd", "ef"]` it gives 1, but the answer is 0.

### Cost

Each word is written backwards once and looked up once, and it has two letters, so the time is O(n). The set can hold every word, so the space is O(n). For 50 words that is 50 looks instead of 1,225 comparisons. You wouldn't feel that here, but you would with a long list.
