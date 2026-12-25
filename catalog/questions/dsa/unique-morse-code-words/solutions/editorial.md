## Keep a list of codes

Two different words can turn into the same string of dots and dashes. Look at `ei` and `s`. The picture below reads them one letter at a time. Watch the last column.

<figure data-figure="join"></figure>

The pieces are joined with nothing between them. So `.` then `..` gives the same three dots as the single letter `s`. Counting different words would be wrong here. We have to count different codes.

The simplest way is to keep a list. Build each word's code, then scan the list for it. If the scan reaches the end without a match, the code is new, so add it. At the end, the length of the list is the answer.

The picture below runs this on the fourth example. The grid has a row for each word and a column for each code kept. A cross is a code that differs. Green is a match, and purple is a code that joins the list.

<figure data-figure="scan"></figure>

It is correct, because a code joins the list only when it isn't there yet. But every scan starts again from the first code. If all 100 words give different codes, that is 4,950 comparisons. For `n` words with codes of up to `L` characters, this is O(n² × L) time. The list takes O(n × L) space.

## Keep a set of codes

The scan asks one question: have we seen this exact code before? A set answers it without going through the other codes. It works out a place from the code itself and looks only there. This is called a hash set.

So for each word:

1. Start with an empty code.
2. For each letter, look up its piece and add it to the end.
3. Add the finished code to the set.

The set keeps one copy of each code, so its size is the answer. The picture below runs this on the same words. Each row now has one filled cell, and no crosses.

<figure data-figure="lookup"></figure>

### Why it is correct

Words count as the same exactly when their codes are equal. A set treats two strings as the same exactly when they are equal too. So it ends with one entry for each different code, however many words gave it.

### The traps

The first is putting the word in the set instead of its code. On `["ei", "s"]` that returns 2, but the answer is 1.

The second is sorting the letters first, so that words with the same letters look alike. Order matters. On `["ab", "ba"]`, the codes are `.--...` and `-....-`, so the answer is 2, not 1.

The third is putting a space between the pieces. Then `ee` gives `. .` and `i` gives `..`, and the two no longer match. On `["ee", "i"]` the answer should be 1.

### Cost

Each letter is read once and adds at most four characters. Adding a code to the set takes time in line with its length, on average. So the time is O(total letters), at most 1,200 here. The set may hold every code, so the space is O(total letters) too.
