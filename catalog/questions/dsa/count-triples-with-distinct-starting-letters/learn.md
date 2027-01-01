## Pattern

Count how many items fall in each group, then multiply the counts instead of listing the combinations.

## Key insight

Names with the same first letter are interchangeable. So three letters make as many triples as the product of their counts, and there are only ten ways to choose three letters.

## Questions that lead there

1. Show `question`. What has to be true of three names for them to count?
2. How would you count the triples with no cleverness at all? Show `every-triple`, then step through it.
3. Look at the two green cells at the end. What is different between them, and did it matter?
4. How many triples is that for 10,000 names?
5. Show `one-choice`, at the names by letter. Can a triple take two names from one column?
6. Say the letters are c, a and k. How many triples begin with those? Now show the next two stages.
7. What if one of the three letters has no names? Show the last stage.
8. So what do we need to know about the list? Show `count-names`, then step through it.
9. How many ways are there to choose three of the five letters? Show `combine`, and ask for each product before you step to it.
10. Could one triple be counted in two of the ten boxes?

## Traps

- **Reading the first letter of an empty name.** Ask what the first letter of an empty name is. Let them run `empty-name-trap`.
- **Looking for the letters anywhere in a name.** Only the first letter matters. Let them run `letters-not-first`, where no triple counts.
- **Letting two of the letters be the same.** Inner loops that start at the letter already chosen, not one past it, multiply a count by itself. Let them run `same-letter`.
- **A total too small for the answer.** In C++ or Java a 32-bit total overflows. Let them run `max-balanced`, where the answer is 80 billion.

## Prerequisites

- Going over a list once and keeping a few counts.
- Nested loops that visit each set of three once.
