## Pattern

Bitmask dynamic programming: build teams one person at a time, and keep the best team for each set of skills.

## Key insight

Two teams that know the same skills are equally useful to whoever joins later, so only the smaller one is worth keeping. With few skills there are few sets, and each set fits in one number.

## Questions that lead there

1. Show `question`. Can one person cover all three skills? Which pairs can?
2. How would you find a smallest team with no cleverness at all? Show `every-group`, then step through it.
3. Why can it stop at the first team that works? How many groups of eight could you pick from 60 people?
4. What if you always took the person with the most new skills? Show `most-new`, then step through it.
5. Two teams know exactly the same skills, and one has fewer people. When could you ever need the bigger one?
6. So what is worth remembering about all the teams built so far? How many sets can 16 skills make?
7. Show `skill-sets`, and step to the first crossed-out team. What did it lose to, and why is that safe?
8. How would you write a set of skills as one number? How do you join two sets?
9. Once every skill is covered, can you stop? Show `one-replaces-two`, then step through it.

## Traps

- **Taking the person with the most new skills.** Ask: "Does the person who adds the most now always belong to the smallest team?" Let them run `most-new-trap`.
- **Keeping everyone who adds something.** Ask: "Once a later person arrives, could an earlier one be dropped?" Let them run `keep-every-new-trap`.
- **Overwriting a kept team without comparing sizes.** Ask what the first crossed-out team would do to the answer. Let them run `example-4`.
- **Using only the new person's skills as the new set.** The team's old skills are lost. Let them run `example-2`.

## Prerequisites

- Subsets and bits: a set of up to 16 items as a number, and bitwise OR to join two sets.
- Dynamic programming, where each state keeps its best answer so far.
