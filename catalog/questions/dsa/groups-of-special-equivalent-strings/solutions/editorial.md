## Try to turn each word into another

Two words can use exactly the same letters and still not be alike. The position of a letter decides where it can go.

Start with one question: can this word become that one? Go through the positions from the left. If a position needs a letter, look for it there, then two further on, then four, and so on. Those are the only places a swap can bring it from. If we find the letter, swap it in. If we don't, the answer is no.

The picture below tries to turn aabb into abab. One swap helps, and then the try fails. The word still has the a it needs, but at an odd position.

<figure data-figure="swapping"></figure>

To count the groups, keep the first word of each group. Try to turn each new word into those first words, one after another. If a try works, the word joins that group. If none does, it opens a new one.

One try for each group is enough. If a word can become the group's first word, it can go on from there to any other word of the group. The picture below walks the fourth example. A cross is a try that failed.

<figure data-figure="every-group"></figure>

It is correct, but look at the crosses. If 1,000 words are all in different groups, that is about 500,000 tries. One try can scan the rest of the word for every position, so it costs O(L²) for words of `L` letters. The total is O(n² × L²) time, and O(n × L) space for the first words.

## Give each word a key

Can a word find its group without trying the others? We need a key: something worked out from one word alone, the same for all the words alike to it and for no others.

Sorting all the letters is the tempting key, since it works for anagrams. The next picture tries it on the first example. Even positions are blue and odd ones orange.

<figure data-figure="whole-word"></figure>

All four words get the same key, so it counts one group where there are two. The key forgot which letters were blue and which were orange.

A swap never moves a letter from one colour to the other. Inside a colour, swaps can put the letters in any order. So only two things matter: which letters are blue, and which are orange. Sort each colour apart and join the two parts, blue first.

The picture below does this on the fourth example. The first word, mate, has m and t in blue and a and e in orange, so its key is `mt|ae`. Watch for the words whose key is there already.

<figure data-figure="two-part"></figure>

Keep the keys in a hash set, which stores each different key once. The number of keys at the end is the number of groups.

### Why it is correct

Moves keep the letters of each colour, so alike words have equal keys. Now take two words with equal keys. Their blue letters are the same, only in another order, and swaps can reach any order. The same holds for the orange letters. So the words are alike.

The order of the two parts matters. In `["abab", "baba"]`, one word has a's in blue and the other has them in orange. The keys `aa|bb` and `bb|aa` differ, and the answer is 2. Sorting the two parts against each other would lose that.

### Cost

Each word of `L` letters is sorted in two halves, which takes O(L log L). For `n` words, that is O(n × L log L) time. The set holds at most one key for each word, so the space is O(n × L).
