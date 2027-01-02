## Pattern

Read a string of codes one whole code at a time, and add up what each code stands for instead of writing it out. The totals live in a count array with one place for each letter.

## Key insight

All the copies that one code stands for are the same letter. So each code changes one total, by one sum, however many copies it has.

## Questions that lead there

1. Show `question`. The string starts with `110#`. How do you know the first code is 1 and not 11?
2. So which character do you look at to decide where a code ends?
3. Once the code is read, how do you find out how many copies there are?
4. How would you get the counts with no cleverness at all? Show `build`, then step through it.
5. How long would the message be for `1[1000000000]`?
6. Look at the twelve letters that `10#[12]` wrote. What did writing them one by one tell you that the marker didn't?
7. So what could you keep instead of the message?
8. Show `add-up`, then step through it. Before each step, ask which total changes and what it becomes.
9. The last code is an A again. Why is the total 2 and not 1?

## Traps

- **Joining two digits without seeing a #.** Ask: "Which digits does this # belong to?" Let them run `ambiguous-ten`.
- **Counting the letter once and then adding the marker too.** Ask: "If the marker says 4, how many copies are in the message?" Let them run `bracket-trap`.
- **Reading only the first digit of a repeat count.** Ask where the number ends. Let them run `last-letter-repeat`.
- **Setting the total instead of adding to it.** Ask what happens when the same letter is coded twice. Let them run `nine-repeats-twice`.
- **Totals in a 32-bit type, in C++ or Java.** Ask how large one total can get after many markers of a billion. Let them run `max-repeats`.

## Prerequisites

- Walking a string with an index that can jump by more than one.
- Turning digit characters into a number.
- A list used as 26 counters, where A is element 0.
