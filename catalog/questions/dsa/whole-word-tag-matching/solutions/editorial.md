## Compare each tag with every word

A tag must equal a whole word. Finding its letters somewhere in the sentence is not enough, so we need to know where each word starts and ends.

Put the sentence in lower case and split it at its spaces. Now we have a list of words. Take one tag, put it in lower case too, and compare it with the words from left to right. If a word is equal, keep the tag and stop. If the words run out, drop it.

The picture below runs this on the second example. Watch the row of `java`, which is not in the sentence.

<figure data-figure="every-word"></figure>

This is correct, because a tag is dropped only after every word has been compared. But each absent tag reads the whole list of words again.

Let `n` be the number of characters in the sentence, `w` its words and `t` the tags. Splitting takes O(n) time and the comparisons take O(t × w). At the limits that is 10,000 tags and about 50,000 words, or 500 million comparisons. The list of words takes O(n) space.

## Read the sentence once, then check each tag

The scan asks the same words the same question for every tag. Yet a tag needs only one fact: is there a word equal to it? It doesn't matter where the word is, or how often it appears.

So read the sentence once and put its lower-case words in a set. A set that finds a value almost at once is called a hash set. The picture below fills it. Watch what happens when `python` and `is` come a second time.

<figure data-figure="keep-words"></figure>

Then each tag takes one lookup, as the next picture shows. Watch `java` again: one lookup settles it, where the scan made seven comparisons.

<figure data-figure="check-tags"></figure>

### Why it is correct

The set holds every word of the sentence, and only whole words. If the tag is in the set, some word equals it. If it is not, no word does. So no tag is missed, and none is kept by mistake.

We go through the tags, not the words. That keeps the tags in their given order, and returns each one once.

### Look for whole words, not letters

It is tempting to skip the split and ask whether the sentence contains the tag. The picture below runs that search on the test `substring-trap`.

<figure data-figure="inside-a-word"></figure>

The word `internationalization` has `nation` inside it, so that search keeps a tag it should drop. In the set, `nation` would have to equal a whole word, and it doesn't.

### Case and spaces

Put both sides in lower case, the words and the tag. But return the tag as it was given: in `mixed-case` the answer is `DaTa`, not `data`.

The sentence may hold several spaces in a row, or nothing but spaces. Splitting at each single space then gives empty pieces. They are not words, so the code skips them.

### Cost

Reading the sentence and filling the set takes O(n) time. Each tag has at most `k` characters, which are put in lower case and looked up once. In total that is O(n + t × k) time on average. At the limits it is one pass over 100,000 characters and 10,000 lookups.

The set holds at most the characters of the sentence, so it takes O(n) space. The C++ code uses a sorted set, so each of its steps with the set takes a few more comparisons.
