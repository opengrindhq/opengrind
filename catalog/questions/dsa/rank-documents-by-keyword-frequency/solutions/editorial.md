## Count every keyword in every document

A score is easy to say: how many words of the document are keywords. The work is in finding it for every document without reading the same words again and again.

The simplest way follows the keywords. Split a document into words. Take the first keyword, read all the words, and count its copies. Then read them all again for the next keyword. The counts add up to the document's score.

The picture below walks the first example. Watch the words at the bottom: each document is read twice, because there are two keywords.

<figure data-figure="count-each"></figure>

This is correct. The keywords are all different, so no word is counted twice. But every keyword costs a full read. With 200,000 words and 1,000 keywords, that is 200 million comparisons.

For W words, K keywords and N documents, the counting takes O(W × K) time. Putting the N documents in order adds O(N log N). The words of one document, the scores and the order take O(W + N) space.

## Keyword set and one pass over the words

Turn the question around. Instead of asking where each keyword is, ask of each word: is it a keyword? One yes or no settles the word for every keyword at once.

To answer fast, put the keywords in a hash set. That is a collection that can say whether it holds a word without comparing it with everything inside. The set is built once, before the first document.

The picture below runs this on the same example. Watch `dog dog cat`: the second `dog` adds to the score just as the first did.

<figure data-figure="one-lookup"></figure>

### Put the documents in order

Now each document has one number. The answer lists indices, so we sort the indices by the scores they point to. The highest score goes first. When two scores are equal, the lower index goes first.

<figure data-figure="in-order"></figure>

In code, each index `d` is sorted by the pair `(-scores[d], d)`. A sort puts small values first, so the minus sign brings high scores to the front. When the first parts are equal, the second part decides, and there small is what we want.

### Why it is correct

The set holds exactly the keywords, so a word adds one to the score only when it is a keyword. Every word is asked about once, so every copy counts and none counts twice. A document with no keywords, or no words at all, keeps its score of 0 and its place in the list.

Sorting in reverse is a near miss. Sorting the pairs `(scores[d], d)` from high to low turns the ties around too. On the first example it returns `[1, 3, 0, 2]`, but document 0 should come before document 3.

### The trap: searching the raw text

It is tempting to skip the split and count each keyword inside the text. The picture below shows what that does to `catalog`.

<figure data-figure="raw-text"></figure>

A keyword must match a whole word. Splitting on spaces first makes sure of that.

### Cost

Building the set takes K steps, and looking up every word takes W steps on average. Sorting the indices takes O(N log N). So the time is O(W + K + N log N). Here that is about 200,000 lookups in place of 200 million comparisons. The set, the scores, the order and the words of one document take O(W + K + N) space.
