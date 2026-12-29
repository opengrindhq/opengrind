## Pattern

Simulate the rounds on one list of strings, matching its two ends and moving inward.

## Key insight

The matches of a round come out strongest first. So the next list is in order too, and the strongest and weakest units left are always at its two ends.

## Questions that lead there

1. Show `question`. Which team does team 1 meet in the first round? And team 2?
2. After the first round, what is a unit? How strong is the unit that holds teams 1 and 8?
3. How would you find the two units of a match with no cleverness at all? Show `search`, then step through it.
4. How many places does the first round read for 65,536 teams?
5. Look at the search again. At which places did it find the two units, every time?
6. Will that still hold in the next round? Which match holds the strongest team, and which match holds the next strongest?
7. Show `order`, then step through it. What do the numbers under the units look like after each round?
8. So with `m` units, which place does place `i` meet? Show `ends`, then step through it.
9. What does writing one match cost, when a unit is a long piece of text?

## Traps

- **Pairing neighbours.** The first unit meets the second, so the two strongest meet at once. Let them run `size-4` and ask who team 1 should meet.
- **Sorting the units as text.** The text 10 comes before the text 2, so the order breaks once a number has two digits. Let them run `size-32`.
- **Writing the weaker unit first.** The rule puts the unit with the stronger team on the left. Let them run `example-1`.
- **Calling it linear.** There are n - 1 matches, but each one copies the text of both units. Ask how many characters one round copies.

## Prerequisites

- Lists, and reading a list from both sides.
- Building a string from smaller strings.
