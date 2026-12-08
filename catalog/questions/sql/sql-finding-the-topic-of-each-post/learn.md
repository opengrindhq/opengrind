## Pattern

Matching whole words in free text against a list of keywords, then gathering the matched ids for each row.

## Key insight

A keyword counts only when it stands alone, with a boundary on each side. Put a space at each end of the text and turn every separator into a space. Then a keyword is a whole word exactly when it sits between two spaces. Compare both sides in one letter case.

## Questions that lead there

1. Look at post 4 in the example. Does any of its words match a keyword? How do you know?
2. Post 1 says 'we pitched the tent near the lake'. If it said tenting instead, would the keyword tent count? What separates tenting from tent?
3. Post 3 has the keyword tent. If it were written 'tent.' or 'tent,' would that punctuation stop the keyword from matching?
4. The keyword hike is stored in lower case, but a post might write HIKE. What should you do to both sides before comparing?
5. If a keyword is the very first word of a text, what stands on its left? How could the search still see a boundary there?
6. Suppose every separator became a space and each text got a space at each end. What would a whole word look like in that text, and how could one search test for it?
7. Once you know which keywords hit each post, how do you list each topic once, and in what order should the ids come?

## Traps

- **Matching inside longer words.** They search for the keyword anywhere in the text. Ask: does bull sit as a word of its own inside bullet points? Run `substring-lookalike`.
- **Matching only exact case.** They miss HIKE when the keyword is hike. Ask: what should HIKE become before the comparison? Run `case-difference`.
- **Counting a topic per keyword.** They list topic 2 once for each matching keyword. Ask: post 1 holds two keywords of topic 2, so how many times should 2 appear? Run `repeated-topic`.
- **Dropping posts with no match.** An inner join removes them. Ask: what should a post with no keyword still show? Run `no-match`.

## Prerequisites

- Text functions for changing letter case and swapping characters.
- Joining two tables and grouping rows.
- Removing duplicate rows from a result.
- Sorting numbers as numbers, not as text.
