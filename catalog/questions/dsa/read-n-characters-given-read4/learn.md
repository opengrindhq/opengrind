## Pattern

Reading in fixed-size pieces. A helper gives up to four items at a time. Ask again until you have enough, and copy only what it says it gave.

## Key insight

The number read4 returns says how many slots at the front of the chunk are new. Copy that many, or the number still missing if that is smaller.

## Questions that lead there

1. Show `question`. How many characters does one read4 give at most, and how many does this call to read want?
2. What do you do when one read4 isn't enough?
3. What is the simplest thing to copy after each read4? Show `copy-all`, then step to the second call.
4. In that second call, which slots did read4 write? Where did the other two characters come from? Now show what is copied.
5. What tells you how many slots are new?
6. Show `file-ends`, then step through it. After the second call returns 2, why do we call once more?
7. What does read return when the file ends before n?
8. Show `buf-full` up to the second call. The chunk has three new characters. How many does buf still need?
9. So how many do we copy each time? Show the last step.

## Traps

- **Copying every slot.** Ask: "Which slots did the last read4 write?" Let them run `six-of-eight-slots`: it returns 8 characters from a file of 6.
- **Dropping a short piece.** Ask: "read4 returned 1. Do we still need that character?" Let them run `orbit-exact-tail`: the last letter is lost.
- **Copying past the end of buf.** Ask: "How many are still missing before this copy?" Let them run `cut-mid-chunk`.
- **Never checking for 0.** Ask what a loop does when the file ends before n. On `example-2` it never ends.
- **Returning n.** Ask what the answer is when n is bigger than the file. Let them run `single-letter-big-ask`.

## Prerequisites

- Arrays, and copying a few items from one to another.
- Loops that can stop for more than one reason.
- Using the number a function returns.
