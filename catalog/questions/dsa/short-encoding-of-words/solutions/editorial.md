## Check each word against every other word

Written on its own, a word costs its letters plus one `#`. But some words come free, because they can be read inside a longer one. The hard part is telling which.

Take `span#spa#`, a string for the fourth example. The picture below reads three words out of it. Step through it and watch where each reading stops.

<figure data-figure="reading"></figure>

Reading always runs to the next `#`. So the only words inside `span#` are `span` and its endings: `pan`, `an` and `n`. An ending is free. A beginning, such as `spa`, is not.

That gives a rule. A word needs its own letters only when no other word ends with it.

The simplest way is to check the rule as written. Take each different word once, and look through all the others for one that ends with it. If there is none, add the word's length plus one.

<figure data-figure="every-pair"></figure>

Taking each word once matters. With repeats left in, two copies of `zz` would each be the other's ending, and neither would be paid for. On the test `all-same`, that mistake returns 0 instead of 3.

It is correct, but every word that stays is checked against the whole list. With 2,000 different words, that is up to about 4 million checks. For `n` words of up to `L` letters, it takes O(n² × L) time. The list of different words takes O(n × L) space.

## Remove every ending from a set of words

Turn the question around. Don't ask which word ends with `an`. Ask `span` which endings it makes free: `pan`, `an` and `n`. A word has at most 7 letters, so it has at most 6 shorter endings. That is far fewer than 2,000 words.

So put all the words in a hash set, a store that finds or drops a word without reading through the others. It also keeps only one copy of a repeated word. Then take each word, and drop each of its shorter endings from the set. The words left at the end are the ones to pay for.

The picture below runs this on the fourth example. Watch the words lose their green when an ending hits them.

<figure data-figure="walk"></figure>

Only `span` and `spa` are left. They cost 5 and 4, so the answer is 9.

### Why it's correct

A word leaves the set only when some longer word ends with it. Then it can be read inside that longer word. If that longer word is dropped too, an even longer one ends with both. So a dropped word is always readable inside a word that stays.

A word that stays ends no other word. Its reading must start with its own letters and stop at its own `#`. No two such words can share a character, so none can be cheaper.

The order of the list doesn't matter. The set holds every word before the first ending is tried. A near miss builds the set as it goes, and drops a word only if a longer one came earlier. On `["me", "time"]` it keeps both words and returns 8. The answer is 5.

### Cost

Each word has fewer than `L` shorter endings. Copying one and looking it up reads up to `L` letters. That is O(n × L²) time. The set takes O(n × L) space.

A trie, a tree that shares common beginnings, also works. Put every word in it backwards, so shared endings become shared beginnings. Each leaf is then a word to pay for. That takes O(n × L) time, with more code.
