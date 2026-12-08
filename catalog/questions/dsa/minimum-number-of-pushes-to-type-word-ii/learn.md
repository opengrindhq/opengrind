## Pattern

Count how often each item appears, then give the most common items the cheapest slots.

## Key insight

Each letter costs the same every time it is typed, so cost times how often it is typed is what matters. Busy letters belong in cheap slots, and the slots are filled in order of cost.

## Questions that lead there

1. Does a letter's cost change when you type it more often, or only where it sits on its key?
2. Which letters should share the cheapest presses if you can only pick eight?
3. How many cheap slots are there in total across all the keys?
4. Once the letters are ordered by how busy they are, how do you find each letter's cost?
5. What happens to the total if a busy letter is moved into a dearer slot?

## Traps

- **First-come order.** Ask: "Does the letter that appears first deserve the cheapest key?" Let them run `freq-trap`.
- **Seven keys instead of eight.** Ask how many keys the phone has that can carry letters. Let them run `eight-distinct`.
- **Giving the cheapest presses to the rarest letters.** Ask: "Should a letter typed six times or one typed once take a one-press place?" Let them run `heavy-late-letter`.

## Prerequisites

- Counting items with an array or a map.
- Sorting a list of numbers.
