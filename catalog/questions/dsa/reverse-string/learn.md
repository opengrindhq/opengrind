## Pattern

Two pointers from opposite ends, where each swap finishes two places.

## Key insight

The first character belongs in the last place, and the last one belongs in the first. They need each other's places, so one swap finishes both and nothing is lost. The part between them is the same task, two characters shorter.

## Questions that lead there

1. Show `question`. Where does the first character end up? Where does the last one?
2. What if you moved each character to the front, one after another? Show `move-to-front`, then step through it.
3. Look at the blue cells. How many places does the last move write? How does that grow with a list of 100,000?
4. Could you write each place only once? What does writing place 0 wipe out?
5. Where could you keep that character safe? Show `write-back`, then step through it.
6. How much memory does that take? What does the question allow?
7. The first character was wiped out by the last. Which place did the last one leave free?
8. So what single action finishes both? Show `swap-ends`, then step through it.
9. What is left to do after one swap, and when is nothing left? Try an odd length, then an even one.
10. What would one more swap do to an even length? Show `one-too-far`, then step through it.

## Traps

- **Giving the reversed list to the name.** Ask: "Does the caller see a change when you give its name a new list?" Let them run `two-letters`.
- **Swapping once too often.** Ask what a second swap of the same pair does. Let them run `four-letters`, then show the picture of one swap too many.
- **Worrying about the middle.** With an odd length one character has no partner. Ask where it belongs. Let them run `example-4`.

## Prerequisites

- Lists and indexing from both ends.
- Swapping two values.
- Changing a list, as opposed to giving a name a new list.
