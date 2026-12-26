## Pattern

Pairs that carry on through chains split the items into groups. Keep the groups with union-find, and name each group by the member you want back.

## Key insight

A letter can become any letter that a chain of pairs leads to, not just its direct partners. If the smaller root wins every join, each root is the smallest letter of its group. So a letter's root is its answer.

## Questions that lead there

1. Show `question`. Which letters of the base string can change at all? Which can't, and why?
2. Does the choice at one position change what you can do at another? So what do you need to know about each letter?
3. What if each letter keeps the smallest letter it is paired with? Show `direct`, then step through it.
4. At the end of `direct`, e keeps c. Is that the best e can do?
5. If each pair is a line between two letters, when are two letters equivalent? Show `walk`, then step through the search from b.
6. Step on through the searches from c, d and e. What is the same every time?
7. If a whole group shares one answer, which letter would make the best name for the group?
8. How can a letter find the name of its group? What would it need to remember?
9. Show `join`, then step through the first two pairs. Which letter gets the new arrow each time, and why?
10. At the third pair, c and e, which two letters are compared, and why not c and e themselves?
11. What does the last pair change, and how do we read the answer now?

## Traps

- **Looking only at direct pairs.** Ask: "Can two letters be equivalent when no single pair holds both?" Let them run `chain-trap`.
- **Naming a group by the first letter of the pair.** Ask: "Which letter should name a group that holds a and b?" Let them run `root-trap`.
- **Linking letters, not roots.** Ask: "When c is paired with b and later with a, what happens to the link between c and b?" Let them run `overwrite-link`.
- **Rewriting the base string pair by pair.** Ask: "You turned d into c. What does the next pair, d and a, now tell you about that c?" Let them run `chain-trap`.

## Prerequisites

- Turning a letter into a number from 0 to 25, and back.
- Following a chain of links until it ends.
- A simple search over points and lines.
