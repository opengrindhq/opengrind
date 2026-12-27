## Pattern

Two pointers, one in each list, both moving forward. Each step uses up at least one segment.

## Key insight

Nothing changes until a segment is used up. So copy the smaller of what is left on the two sides in one go, move past the side that reached 0, and keep the leftover on the other side.

## Questions that lead there

1. Show `question`. The first source segment has more bytes than the first destination segment has room. Where do the extra bytes go?
2. Could you match the segments by position and add up the smaller sizes? Show `paired`, then step through it. What do the red boxes tell you?
3. Copying one byte at a time follows the rules. How many steps is that for 100,000 segments of 10,000 bytes?
4. While you copy byte by byte, when does anything change?
5. So how many bytes can you copy in one go? What two amounts do you need to know?
6. After that copy, which side moves on? What does the other side keep?
7. Show `walk`, then step through it. Before each step, ask which of the two current segments ends first, and how many bytes will move.
8. At the empty segment, how many bytes move? Is the copy finished?
9. How many steps can there be, at most?
10. If you need only the count, what decides it? Could you find it from the two totals?

## Traps

- **Pairing segments by position.** The leftover bytes and room are lost. Let them run `zip-trap`: it returns 3, and the answer is 5.
- **Stopping after the first source segment.** Later segments still hold bytes. Let them run `example-1`: it returns 3, and the answer is 9.
- **Stopping when a step copies nothing.** An empty segment gives a step of 0, and the copy goes on after it. Let them run `leading-empty`: it returns 0, and the answer is 4.
- **Reading the next size without checking the end.** Once the last segment is used up, there is no next one. Let them run `one-each`: Python stops with an index error.
- **Copying one byte at a time.** It is correct but far too slow. Let them run `max-full`, with a billion bytes to copy.

## Prerequisites

- Arrays, and a loop with an index.
- The smaller of two numbers.
