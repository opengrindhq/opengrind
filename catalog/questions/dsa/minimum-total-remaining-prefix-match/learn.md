## Pattern

Count by a key. When every match is worth the same, the best choice is the most common key.

## Key insight

Each string that starts with S loses exactly N letters. So the cost depends only on how many strings share their first N letters.

## Questions that lead there

1. Show `question`. How long must S be, and what happens to a string that doesn't start with it?
2. Pick one string. Which choices of S would cut it? How many such choices are there?
3. How many letters does that string lose? Would a longer string lose more?
4. What can S do to a string shorter than N?
5. So how many choices of S are worth looking at? Show `group`, and stop before the first repeat.
6. Two strings begin with the same N letters. What does that S delete now? Step through the rest of `group`.
7. You know how many strings each choice cuts. How do you get the letters deleted? Show `pick`, then step through it.
8. Two choices delete the same amount. Which one do you return?
9. What if the table is empty at the end? What does every S delete then?

## Traps

- **Returning the first prefix to reach the top count.** Ask: "Does the order of the strings matter in a tie?" Let them run `tie-break-trap`.
- **Counting strings shorter than N.** A short string's first letters are not N letters long. Let them run `lengths-rising`, where every prefix counts once and the shortest string wins by mistake.
- **Taking the smallest prefix without looking at the counts.** The alphabet only settles ties. Let them run `best-inside`.
- **Returning an empty string when nothing is long enough.** S still needs N letters. Ask which string of that length is smallest, then let them run `all-short`.

## Prerequisites

- Taking the first few letters of a string.
- Counting items in a hash map.
- Alphabetical order of strings of the same length.
