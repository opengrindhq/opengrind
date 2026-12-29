## Pair the letters, cheapest pairs first

Pricing one replacement is easy. The hard part is choosing which letter should turn into which.

The simplest try is to compare the words place by place and pay wherever they differ. The picture below does that for `s = "planet"` and `t = "novels"`. Watch the bill grow at every place.

<figure data-figure="in-place"></figure>

It charges 8, but the answer is 4. The words share `l`, `n` and `e`. They sit in different places, and an anagram doesn't care about places.

So forget the places. In the end, every letter of `s` has become one letter of `t`. A repair is therefore a way to **pair** the letters of the two words. A pair costs 0 if the letters are equal, 1 for a vowel with a consonant, and 2 otherwise.

Make the pairs in three rounds:

1. Pair equal letters, for free.
2. Pair a leftover vowel with a leftover consonant, at 1.
3. Pair whatever is left, at 2.

In each round, every letter of `s` that still waits scans `t` for a partner nobody has used. The picture below runs the rounds on the same words. Watch the last letter of planet: it waits twice before it finds a partner.

<figure data-figure="cheapest-first"></figure>

### Why it is correct

Keeping a shared letter is always safe. Suppose we replace an `e` of `s` while another letter turns into an `e`. That is two replacements, so it costs at least 2. Keep the `e` and turn the other letter straight into what the `e` became. That is at most one replacement, so it costs at most 2.

In the second round, vowels of `s` use only consonants of `t`, and consonants of `s` use only vowels of `t`. No pair takes a letter that the other direction needs. So the round makes as many pairs at 1 as there can be.

The rounds matter. If each letter took its cheapest partner at once, `a` could take the `n` of `novels`, which the next letter keeps for free. The bill then comes to 6.

### Cost

Each letter may scan all of `t` in each of three rounds, so the time is O(n²). For 100,000 letters that is billions of checks, which is too slow. The lists of used letters and costs take O(n) space.

## Match equal letters, then pair the rest by type

The rounds never cared which partner a letter found, only how many pairs each round made. Counts can tell us that.

Count each letter in both words. The smaller count is how many copies they share, and those are free. Take them away, then count what is left by kind.

- Vowels left in `s` pair with consonants left in `t` at 1. The smaller number is how many such pairs there are.
- Consonants left in `s` pair with vowels left in `t` at 1, again as many as the smaller number.
- Every other pair costs 2.

So charge 2 for every leftover letter of `s`, then take off 1 for each pair of a vowel with a consonant. The picture below works that out for the same two words.

<figure data-figure="by-kind"></figure>

### Why it is correct

These are the same three rounds. After the shared copies are gone, no letter is left in both words. So two leftovers of the same kind always differ, and they really cost 2.

The usual slip is to count only one direction. On `xyz` and `aei` every pair turns a consonant into a vowel. Code that counts only vowels turning into consonants finds no pair at 1 and returns 6 instead of 3.

### Cost

Reading the two words takes O(n) time. The rest works on 26 counts, whatever the length. So the time is O(n) and the extra space is O(1). Taking the cheapest choice first, when it can't spoil a later one, is called a greedy choice. Here the counts make it fast.
