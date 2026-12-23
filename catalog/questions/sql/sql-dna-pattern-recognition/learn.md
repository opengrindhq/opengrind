## Pattern

Testing a text for a few fixed groups of letters, each in its own place, and giving one 1 or 0 flag for each test on every row.

## Key insight

Say where the letters must be before writing the test. A pattern covers the whole text, and a star takes any letters. No star in front holds the letters to the front, no star behind holds them to the end, and a star on both sides lets them be anywhere. Three G's in a row are one group of letters, GGG, not a count.

## Questions that lead there

1. Work out the four flags for these six samples by hand. Which sample holds ATG and TAG and still gets 0 for both? (picture: wanted)
2. Suppose we look for ATG anywhere in the text. Which sample gets a wrong 1? (picture: front)
3. A star takes any letters, or none. Which star must go, so that nothing can come before ATG? (picture: front)
4. Now the stop codons. Where does the star go this time, and how do you allow any of the three? (picture: end)
5. ATAT can be anywhere. In sample 21, which letters does each star take? (picture: stars)
6. Samples 23 and 24 have the same number of G's. Why should only one of them get has_g_run? (picture: run)
7. What should the test look for, if a count can't tell those two apart? (picture: run)
8. Sample 24 begins with a small atg. What must the comparison do with it? (picture: capitals)
9. Sample 22 has none of the four patterns. Does it belong in the result? (picture: every-sample)

## Traps

- **Looking for a stop codon anywhere.** A TAA or TAG in the middle gets a 1. Ask: "What are the last three letters?" Let them run `stop-codon-inside`.
- **Looking for ATG anywhere.** An ATG in the middle gets a 1. Ask: "What comes before the ATG?" Let them run `start-codon-inside`.
- **Counting the G's.** G's that are apart get a 1. Ask: "Are any three of the G's side by side?" Let them run `scattered-g`.
- **Ignoring capitals.** A small atg gets a 1. Ask: "Is atg stored with the same letters as ATG?" Let them run `lowercase-letters`.
- **Keeping only samples with a pattern.** A sample with four 0s disappears. Ask: "How many rows should come back?" Let them run `one-of-each`.

## Prerequisites

- Writing a CASE that gives 1 or 0.
- Matching a text against a pattern, or cutting letters out of it.
- Joining tests with OR.
- Sorting a result with ORDER BY.
