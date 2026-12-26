## Pattern

Dynamic programming over a few states: sort the strings into groups that can grow in the same ways, and carry one count for each group from letter to letter.

## Key insight

The next letter depends on two numbers only: how many b's and how many c's there are. That is two times three, so six counts replace every string.

## Questions that lead there

1. Show `question`. Which limit does each of the last two strings break?
2. How would you count the valid strings with no cleverness at all? Show `every-string`, then step through it.
3. How many strings is that for 40 letters?
4. On the last step, compare the lines ab and ba. Why are they green in the same columns?
5. So what must you know about a string to say which letter may come next?
6. How many values can each of those numbers take? How many groups does that make?
7. Take a string with no b and one c. Which group is it in after adding a? After b? After c?
8. Which groups can't take a b? Which can't take a c?
9. Show `six-counts`, then step through it. Before each step, ask what the blue boxes will hold.
10. Take the last letter off a valid string. Is what's left valid too? Why does that mean none is missed?

## Traps

- **Allowing only one c.** Ask: "Is acbc valid?" One letter still gives 3. Let them run `example-2`.
- **Counting only strings with exactly one b.** Ask whether the string a alone is valid. Let them run `example-1`.
- **Adding into the old counts.** Ask: "Is this count from before this letter or after it?" Let them run `example-1`.
- **Leaving out the modulo, or using another one.** Ask how big the exact count is for 2000 letters. Let them run `mod-wrap`.
- **Trying every string.** Ask how many strings of 20 letters there are. Let them run `twenty-letters`.

## Prerequisites

- A loop that builds new values from the previous ones.
- Taking a sum modulo a number as you go.
