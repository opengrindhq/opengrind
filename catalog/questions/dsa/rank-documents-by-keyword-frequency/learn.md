## Pattern

Put the words you keep asking about in a hash set, score each item in one read, then sort the indices by score.

## Key insight

Ask each word whether it is a keyword, not each keyword where it is. One lookup settles the word for every keyword at once, so each document is read once. After that, only the order is left: highest score first, lower index first on a tie.

## Questions that lead there

1. Show `question`. What is the score of each document? Which two are equal?
2. How would you score one document with no cleverness at all?
3. Show `count-each`, then step through it. How many times is each document read, and why?
4. With 1,000 keywords, how many times would each document be read?
5. Suppose you read a document only once. What would you need to know about each word as it goes by?
6. What could you prepare from the keywords, before the first document, to answer that quickly?
7. Show `one-lookup`, then step through it. When the set says no, what does that tell you about all the keywords? What does the second copy of a word do?
8. The scores are known. What exactly does the answer list: scores, texts or indices?
9. Show `in-order`, then step through it. Which rule places the two documents with equal scores?
10. What if you skipped the split and looked for each keyword in the raw text? Show `raw-text`, then step through it.

## Traps

- **Counting inside longer words.** Ask: "Is a longer word that starts with a keyword the same word?" Let them run `substring-trap`.
- **Turning ties around.** Sorting score and index together in reverse puts the higher index first on a tie. Ask: "Two documents score the same. Who goes first in your sort?" Let them run `tied-scores`.
- **Counting different keywords.** Ask: "If a keyword is in the document three times, what does it add?" Let them run `rising`.
- **Leaving out documents that score nothing.** Ask: "How many indices must the answer have?" Let them run `no-hits`.

## Prerequisites

- Splitting a string into words.
- Sets: building one, and asking whether it holds a word.
- Sorting a list by a value worked out for each item.
