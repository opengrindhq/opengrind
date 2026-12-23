## Pattern

Sort the paths as text, then one pass that compares each path with the last folder kept.

## Key insight

A slash sorts before every letter and digit. So in sorted order, all the folders inside a folder come right after it. The last folder kept is the only one that could contain the next path.

## Questions that lead there

1. Show `question`. Which of these folders lie inside another one, and how can you tell from the text?
2. `/apple` begins with `/app`. Is it inside `/app`? What has to come next in the text?
3. With no cleverness at all, how would you find the folders to drop? Show `every-pair`, then step through it.
4. Which folders cost the most checks, the ones dropped or the ones kept? What is that for 40,000 folders?
5. What order would put a parent before everything inside it?
6. Sort `/apple`, `/app/log` and `/app`. Which comes second, and which character decides it?
7. So where are all the folders inside `/app`? Can anything else sit among them?
8. Show `walk`, then step through it. Before each step, ask: does this row begin with the last folder kept plus a slash?
9. At `/apple`, how do we know that nothing further down is inside `/app`?
10. What if each row were compared with the row above it? Show `neighbour`, then step through it.

## Traps

- **Leaving out the slash.** Ask whether `/pa` is inside `/p`. Let them run `prefix-share-trap`.
- **Not sorting.** A subfolder can be listed before its parent. Let them run `subfolder-first-trap`.
- **Comparing with the row above.** It may be a folder that was dropped, so a second subfolder survives. Let them run `siblings-under-root`.

## Prerequisites

- Sorting strings, and how two strings are compared character by character.
- Checking whether one string begins with another.
