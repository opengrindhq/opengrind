## Pattern

Finding whole words from a keyword table in free text, then gathering the matched ids into one list for each row.

## Key insight

A word can end at a space, at a separator, or at the edge of the text. Turn every separator into a space and add a space at each end, and all of these look the same. Then one search, for a space, the keyword and a space, finds whole words only. Compare both sides in small letters.

## Questions that lead there

1. Work out the list for each of these four posts by hand. Which keywords does each one hold? Why does bullet list get no topic? (picture: wanted)
2. Suppose we search for the keyword's letters anywhere in the post. Which keyword is missed because of a capital, and what should we do to both sides? (picture: anywhere)
3. Which keyword is still found by mistake? What does this search not check? (picture: anywhere)
4. What stands on each side of a word in the middle of a sentence? If we ask for that on both sides, what happens to bullet, and what happens to the real keywords? (picture: spaces)
5. A small camp ends with a keyword. What could we add to the text so that its last word looks like a word in the middle? (picture: spaces)
6. Tent has a comma after it, and bull has an apostrophe. How could you change the text so that the same search finds them too? (picture: cleaned)
7. The first post has two keywords of topic 2. How many rows does the join give for that topic, and how many should be left? (picture: topics)
8. The first post has topics 2 and 10. What order do they get when they are sorted as text, and what order do we want? (picture: topics)
9. If the lists are made from the matches alone, which post has no row? Which table should decide the rows? (picture: every-post)

## Traps

- **Searching for the letters anywhere.** A keyword inside a longer word counts by mistake. Ask: "Is bull a word of its own in bullet points?" Let them run `substring-lookalike`.
- **Comparing the text as stored.** A keyword in capitals is missed. Ask: "Is HIKE the same word as hike here?" Let them run `case-difference`.
- **Forgetting the separators.** A keyword with a full stop or a bracket next to it is missed. Ask: "What stands on each side of sail in (sail)?" Let them run `punctuation-edge`.
- **Listing a topic once for each keyword.** Two keywords of one topic list it twice. Ask: "Tent and camp are both under topic 2. How many times should 2 appear?" Let them run `repeated-topic`.
- **Sorting the ids as text.** Topic 10 comes before topic 2. Ask: "Which is smaller, 2 or 10, and which comes first as text?" Let them run `numeric-order`.
- **Dropping posts with no match.** The join has no row for them. Ask: "What should a post with no keyword show?" Let them run `no-match`.

## Prerequisites

- Joining two tables on a condition that isn't equality.
- Functions that change a text: small letters, swapping one character for another, joining two texts.
- Removing repeated rows, and gathering many rows into one.
- NULL: what a subquery gives when it finds no row, and how to put another value in its place.
