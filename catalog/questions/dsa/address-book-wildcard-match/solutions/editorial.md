## Compare one stored address at a time

The matching address can be anywhere in the book, and the book is in no useful order. So we have to be ready to look at every address.

The most direct way compares all four fields of every address, then asks whether any address matched. That is four comparisons for each address, and it is correct. It wastes a little work: it reads the rest of an address that has already failed, and the rest of the book after a match.

**One field that differs rules out its address, and one address that matches settles the answer.** So we leave an address at its first field that differs, and we leave the book at the first match.

The empty fields are what make this more than a plain search. An empty query field is a wildcard: it accepts any value, so it can never rule an address out.

The picture below looks for number 20 in Reno, UT, with the street left empty. Watch the last column: the first two addresses differ only there.

<figure data-figure="first-match"></figure>

### When nothing matches

A match is known as soon as we find it. A `false` has to wait until every address is ruled out. Watch how long it waits in the next picture. The second example asks for 12 Elm Avenue, Springfield, IL. Each of those values is in the book, but no single address has them all.

<figure data-figure="all-fail"></figure>

So `return false` goes after the loop over the addresses, never inside it.

### Why it's correct

We return true only when no field ruled the address out. Then every query field that isn't empty is equal, which is what a match means. We return false only after each address showed a field that differs, so none of them can match.

Three near misses break this:

- **Comparing an empty query field as text.** Stored fields are never empty, so an empty query field would equal nothing. In the first example the answer would be false, but it is true.
- **Saying yes at one equal field.** In the second example the number 12 is equal, but the street differs.
- **Answering from the first address alone.** In the first picture, the match is the second address.

A query with four empty fields needs no special case. Nothing can rule out the first address, so the answer is true.

Compare the text exactly as it is stored. A leading space or a different case makes two fields differ.

### Cost

There are at most four comparisons for each of the n addresses, and a field has at most 50 characters. That is O(n) time. Stopping early saves work on many inputs, but not in the worst case: the only match may be the last address, or there may be none.

We store a flag and a position, so the extra space is O(1).
