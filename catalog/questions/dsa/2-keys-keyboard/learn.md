## Pattern

A count built by multiplying. One copy and its pastes multiply the screen, and the cost is the number it is multiplied by.

## Key insight

One long jump can always be cut into two shorter ones for no more steps. So cut until nothing splits: the answer is the sum of the prime factors of n.

## Questions that lead there

1. Show `question`. How would you reach 6 letters? How many steps did you use?
2. You copy 3 letters and paste twice. How long is the screen now, and what did it cost?
3. So what does one copy with its pastes do to the length? What does that cost?
4. Say you want 6 letters. Which shorter screens could you copy just before the end, and why not 4?
5. How do you find the cheapest of them? Show `every-copy`, then step through it.
6. Show `cut`, only the letters. What does one long jump to 12 cost? What if you go times 2 and then times 6?
7. When could two short jumps cost more than the long one? Now show the rest of `cut`.
8. If cutting never hurts, when do you stop cutting? What are the pieces called?
9. How would you find those pieces for a given n? Show `last-jump`, then step through it.
10. Why can the search stop once d × d is larger than what is left?

## Traps

- **Counting the factors.** Ask: "Which jumps take you to 8 letters, and what does each one cost?" Let them run `eight`.
- **Trying only 2 and 3.** Ask: "What does your method pay for 25 letters? Can you do it in fewer?" Let them run `twenty-five`.
- **Losing the leftover.** The loop can end with a number above 1 still unpaid. Let them run `seven`.
- **Forgetting that n can be 1.** Ask: "How many steps to show one letter?" Let them run `one-letter`.

## Prerequisites

- Integer division and remainders.
- What a divisor and a prime number are.
- Filling a list where each answer uses earlier ones.
