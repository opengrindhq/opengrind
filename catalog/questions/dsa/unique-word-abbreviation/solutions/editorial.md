## Scan on every call

Checking one word is easy. The hard part is the count: up to 5,000 calls about the same 30,000 words.

Start with one call. A dictionary word clashes with the asked word when two things hold. It has the same abbreviation, and it is a different word. So read the dictionary, abbreviate each word, and return false at the first clash. If no word clashes, return true.

The picture below asks about `deer`. Watch what happens when the scan meets `deer` itself.

<figure data-figure="scan"></figure>

The answer is right, because every word that could clash is checked. But a call may read all n words, so it costs O(n) time. With 5,000 calls on 30,000 words, that is up to 150 million abbreviations. The object holds the words, which takes O(n) space.

Most of that work repeats. The dictionary never changes, so `door` has the abbreviation `d2r` on every call.

## Group by abbreviation

A word can only clash with words that share its abbreviation. So put those words together once, and let each call look only there.

When the object is made, abbreviate every dictionary word and add it to the group for its abbreviation. This is a hash map: you give it an abbreviation, and it gives back that group. Each group is a set, a collection that keeps one copy of each word.

In the picture below, watch the second `card`. It finds its group and changes nothing.

<figure data-figure="build"></figure>

Now a call abbreviates its word and looks up one group. The answer is true in two cases: there is no such group, or the group holds the asked word and nothing else.

The picture below makes four calls on those groups. The calls for `card` and `cord` read the same group and get different answers.

<figure data-figure="ask"></figure>

### Why it's right

Every dictionary word is in exactly one group, the one for its abbreviation. So a word that clashes with the asked word must be in the group we read. If that group holds only the asked word, no clash exists anywhere.

Three shortcuts look right and fail:

- **False whenever the group exists.** The group may hold only the asked word. On the test `exact-match-only`, the dictionary is `dog` and the call is `dog`, so the answer is true.
- **True whenever the group holds one word.** That word may be a different one. On `shared-abbr`, the dictionary is `dig` and the call is `dog`, so the answer is false.
- **True whenever the group contains the asked word.** Another word may be there too. On `repeated-plus-other`, the group holds both `dog` and `dig`, so both calls return false.

Counting the words, instead of keeping a set, fails as well. On `repeated-entry` the dictionary lists `dog` three times. A count of three looks like a clash, but it is one word.

### Cost

Making the object reads each dictionary word once. That takes time in proportion to the total number of letters, and so does the space, since each different word is kept once.

A call abbreviates one word, looks up one group, and compares at most one word. That takes O(L) time for a word of L letters, however long the dictionary is. A group of two or more words is false at once, so its words are never read.
