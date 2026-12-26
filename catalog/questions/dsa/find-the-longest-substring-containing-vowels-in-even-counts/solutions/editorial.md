## Check every substring

A stretch can fail now and be good one letter later. In `eeee`, one `e` is an odd count, two are even, and three are odd again. So we can't give up on a start early.

The simplest way is to try every stretch. Fix a start and take in one letter at a time. We don't need the counts themselves, only whether each one is odd or even. A vowel switches its own count between the two, and a consonant changes nothing. When all five counts are even, the stretch is good.

The picture below runs this on `eeee`. Each step settles one cell of the grid, whose row is the start and whose column is the end.

<figure data-figure="every-stretch"></figure>

It is correct, because no stretch is skipped. But 500,000 letters make about 125 billion stretches. That is O(n²) time and O(1) space, which is far too slow. Every row reads again letters that the row above already read.

## One pass over the prefix states

Read the string once from the front, and never start the counts again. After each letter, the five counts describe a prefix: all the letters read so far.

Now take two prefixes whose five counts are odd and even in the same places. Between them, each vowel went from odd back to odd, or from even back to even. So it appears an even number of times there, and the stretch between the two prefixes is good.

That gives each letter one question: which earlier prefix looks the same? If there are several, the shortest one leaves the longest stretch. So we only store the first prefix with each pattern of odd and even.

1. Start with the empty prefix: no letters, and all five counts even.
2. For each letter, switch its count if it is a vowel.
3. If this pattern was seen before, the stretch's length is this prefix's length minus the stored one. Keep the longest.
4. If not, store this prefix's length for the pattern.

The picture below runs this on the fourth example, `aauebex`. Each column is a prefix. Look for an earlier column with purple in the same places. At the last step there are two of them.

<figure data-figure="matching-columns"></figure>

In code, the pattern is one number with a bit for each vowel: 1 for odd, 0 for even. This is called a bitmask. Switching a count is an XOR with that vowel's bit. The code calls the number `state`.

### Why nothing is missed

Take the longest good stretch. Every vowel appears in it an even number of times. So the prefix just before it and the prefix at its end have the same pattern. When we reach that end, the pattern is already stored, with the shortest prefix that has it. So we measure a stretch at least that long, and it is good too.

### Two slips to avoid

Storing the latest prefix instead of the first cuts the stretch short. The picture below shows it on `eeee`, where the answer is 4.

<figure data-figure="latest-trap"></figure>

The other slip is leaving out the empty prefix. On the first example, `eieio`, the best stretch starts at the front. Without the empty prefix nothing matches, and the code returns 0. The answer is 4.

### Cost

Each letter takes one switch and one lookup, so this is O(n) time. Five counts can be odd or even in only 2 × 2 × 2 × 2 × 2 = 32 ways. So we store at most 32 lengths, however long the string is, and that is O(1) space.
