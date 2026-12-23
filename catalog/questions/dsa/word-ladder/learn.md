## Pattern

Shortest path when every move costs the same: breadth-first search. The links are never built up front, since a word's neighbours can be made by changing one letter.

## Key insight

A queue takes words in order of ladder length, so the first time a word is reached is by a shortest ladder. A word can only move to 25 others for each letter, so make those and look them up.

## Questions that lead there

1. Show `question`. Which words can come right after the start word, and why?
2. When are two words one move apart? How would you find every such pair? Show `pairs`, then step through it.
3. A ladder is a path along those links. Would you take the first path you find? Show `detour`, then step to the end.
4. What order of visiting words would never miss a shorter ladder? Show `rounds`, then step through it.
5. In `rounds`, `word` points at `ward` after `card` has reached it. Why is it safe to leave `ward` alone?
6. How many pairs is that comparison for 5,000 words? How many of them are links, at most, for one word?
7. So how could you find a word's neighbours without looking at the whole list? Show `changes`, then step through it.
8. When should a word be crossed off the list: when it joins the queue, or when it leaves?
9. How would the search show that the end word can't be reached?

## Traps

- **Ending on an unlisted word.** Ask whether the last word has to come from the list. Let them run `end-not-listed`.
- **Taking the first chain found.** Ask whether the first route to the end is the shortest one. Let them run `detour-trap`.
- **Counting moves.** Ask how many words a ladder of one move has. Let them run `one-step-single-word`.
- **Coming back to the start word.** It may be on the list too. Let them run `begin-on-list`.

## Prerequisites

- Graphs as nodes and links.
- A queue: join at the back, leave from the front.
- Sets for looking up a word quickly.
