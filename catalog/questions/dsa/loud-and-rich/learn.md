## Pattern

Topological sort that carries a value: take each person after everyone above them, and pass the quietest name found so far to the people directly below.

## Key insight

A person's answer is the quietest among themselves and the answers of the people directly above. If everyone above is finished first, those few answers stand for the whole group, and no search is needed.

## Questions that lead there

1. Show `question`. Who has nobody above them, and what do they answer?
2. Who is in the group of person 0? How did you find them?
3. How would you do that for everyone, with no cleverness at all? Show `search-up`, then step through it.
4. Compare row 0 of the full grid with rows 1 and 4. What do you see?
5. So if persons 1 and 4 already know their answers, what must person 0 compare?
6. When is it safe for person 0 to pass a name on? How can we notice that moment?
7. Show `hand-down`, then step through it. Person 0 gets a name from person 1. Why don't they join the line yet?
8. Person 5 is above person 0 by two routes. Does hearing about them twice do any harm?
9. What if we compared only the people directly above? Show `one-arrow-up`, then step through it. What did person 1 never hear?

## Traps

- **Looking only one link up.** The quietest person may be two or more links away. Let them run `two-steps-up`.
- **One pass over the pairs in the order given.** A pair can be read before the richer person has heard from those above. Let them run `poorest-pair-first`.
- **Joining the line too early.** A person who joins after the first name, and not after the last, passes on a name that may still change. Let them run `random-dag`.
- **Comparing the people's numbers, not their levels.** The answer is a person, but the comparison is between levels. Let them run `example-2`.
- **Following the pairs the wrong way.** A pair puts the richer person first, and names travel from richer to poorer. Let them run `linked-pair`.

## Prerequisites

- Graphs as lists of links, and counting the links into a node.
- A queue: first in, first out.
- Keeping the smallest value seen so far.
