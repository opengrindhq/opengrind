## Compare each word with each group

Two anagrams can look nothing alike. Put stone next to onset, and you have to check the letters to see that they match.

The simplest way is to build the groups as we go. Take each word and compare it with the first word of each group. If one is an anagram, join that group. If none is, open a new group.

The picture below walks the first example. The grid has a row for each word and a column for each group. A cross is a comparison that failed. Green is the group the word joins, and purple is a group it opens.

<figure data-figure="compare"></figure>

It is correct: an anagram of a group's first word is an anagram of the whole group. But each word starts again from the first group. If none of 10,000 words match, that is about 50 million comparisons, and each one sorts two words. For words of up to `L` letters, this is O(n² × L log L) time. The groups take O(n × L) space.

## Group by the sorted letters

Those crosses are wasted work. Can a word find its group without trying the others?

Shuffling a word changes the order of its letters and nothing else. So undo the shuffle: sort the letters. Stone, tones and onset all become enost. That string works as a key, a label to look up.

Keep a table from key to words. For each word:

1. Sort its letters to get the key.
2. If the key is in the table, add the word to that key's list.
3. If not, start a new list under that key.

The picture below runs this on the same words. Watch the sorted line repeat while the words differ. In the grid, each word now fills one cell.

<figure data-figure="sorted"></figure>

A table that finds a value by its key like this is called a hash map. At the end, its lists are the answer.

### Why it is correct

Anagrams hold the same letters, so they sort to the same string. Two words that sort to the same string hold the same letters, so they are anagrams. Each group gets exactly one key, and each key exactly one group.

A word with no anagram still has a key, so it stays in the answer as a group of one. An empty word sorts to an empty string, which is a key like any other.

### Cost

Sorting a word of `L` letters takes O(L log L), so the total is O(n × L log L) time. The words and keys take O(n × L) space.

## Group by the letter counts

We only need to know which letters a word has, and how many of each.

The "how many" matters. The picture below tries a key that leaves it out, on `["aab", "ab", "ba", "abb"]`. Compare the colours in the word with the colours in the key.

<figure data-figure="which-letters"></figure>

All four words get the key ab, so words that are not anagrams share a group. The key has to keep the counts.

Sorted letters do keep them. The next picture sorts the same four words. Each colour's length is that letter's count.

<figure data-figure="every-copy"></figure>

So write the counts down directly. Give each word 26 counters, one for each letter of the alphabet, all starting at zero. Read the word once and add one to each letter's counter. The word aab counts two a's and one b, while ab counts one of each. The finished counts are the key. Two words share them exactly when they are anagrams, so the table works as before.

### The trap in the key

Some languages need the counts turned into text first. Keep a separator between them. Without one, eleven a's give 11 then 0, and one a with ten b's gives 1 then 10. Both start 110, and the rest is zeros, so two different words share a key.

### Cost

Each letter is read once, so this is O(n × L) time, plus 26 counters to set up for each word. The words take O(n × L) space, and each group's key holds 26 counts.
