## Keep a list and scan it

Store every copy in a list. `insert` appends the word. `count_words_equal_to` counts the entries that match. `count_words_starting_with` reads each entry and checks its beginning. `erase` removes one entry.

This is correct and simple, but every question reads the whole list. With up to 30,000 calls, a long run of prefix questions reads many words each time. Each call costs O(total letters) time, and the list uses O(total letters) space.

## Count every prefix in a hash map

Keep one map from each whole word to its copy count, and one map from each prefix to the number of copies that start with it. `insert` adds one to the count of the word and to the count of each of its prefixes. `erase` subtracts one the same way. Each question is then one lookup.

Each insert or erase copies every prefix of the word, so it costs O(L^2) time for a word of length L. A question costs O(L) to hash its text. Space grows with the number of distinct prefixes.

## Count on a walk through the letters

Each node holds links to the letters that can follow it, plus two counts. The pass count is the number of stored copies that start with the text up to this node. The end count is the number of copies that end exactly here.

Take the first example. Insert pear, then pea twice. The node for pea has a pass count of 3, from pear and both copies of pea, and an end count of 2. So `count_words_equal_to("pea")` is 2. The node for pe has a pass count of 3, so `count_words_starting_with("pe")` is 3. Erasing pea lowers the pass count of p, e and a, and the end count of pea. Now pea is 1 and pe is 2.

Insert and erase walk the word once and change counts on every node they pass. Each call costs O(L) time, where L is the length of the text asked about. Space is O(total letters not shared between words).
