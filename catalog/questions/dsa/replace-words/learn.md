## Pattern

Store the roots in a trie, mark where each one ends, and walk each word down it until the first mark.

## Key insight

A walk from a word's first letter passes shorter roots before longer ones. So the first marked node is the shortest root the word starts with, and the walk can stop there.

## Questions that lead there

1. Show `question`. Which roots does `cardigan` start with, and which one do we want?
2. Why do `cat` and `do` stay as they are?
3. How would you find the shortest root with no cleverness at all? Show `scan`, then step through it.
4. After `card` matches `cardigan`, why can't we stop checking?
5. Which letters of `cardigan` were read more than once? How much work is this for 1,000 words and 1,000 roots?
6. What do `card` and `car` share? How could we store that part only once?
7. Show `build`, then step through it. What does `car` add to the tree?
8. What would go wrong without the double outlines?
9. Read `cardigan` down the tree. Which root do you meet first, and could a shorter one come later?
10. What are the three ways a walk can end? Show `walk`, then step through it.
11. How many times is each letter of the sentence read by a walk?

## Traps

- **Taking the first matching root in the list.** Ask: "Does the list come in order of length?" Let them run `shortest-wins`.
- **Walking on to the longest root.** Ask: "You passed a mark. Can a root further down be shorter?" Let them run `longest-trap`.
- **Cutting a word where the walk ends, mark or no mark.** Ask: "Is what you have walked a whole root, or only the start of one?" Let them run `root-longer-than-word`.
- **Dropping a word that no root starts.** Ask: "What should a word become when the walk passes no mark?" Let them run `no-match`.

## Prerequisites

- Splitting a sentence into words and joining them again.
- Maps or arrays looked up by a letter.
- Following a path down a tree one step at a time.
