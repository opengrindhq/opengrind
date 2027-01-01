## Pattern

Keep the smallest state that answers every call, and update it in place: work out all the new values first, then store them.

## Key insight

Each new part of a product needs both old parts. So compute the new real part, `ac - bd`, and the new imaginary part, `ad + bc`, from the old values before storing either one.

## Questions that lead there

1. Show `question`. What must the object remember between calls?
2. What does `plus` do to each part? Does either sum need the other part?
3. What is i times i? So what is 3 + i, times i?
4. You can already add. How could you multiply by 2 + 3i using only adding? Show `copies`, then step through it.
5. How many rounds of adding does it take to multiply by 10,000 + 10,000i? What could replace adding the same value many times?
6. Multiply out (3 + i)(2 + 3i) by hand. How many products are there, and which of them are real? Show `products`, then step through it.
7. Why is one of the two real products taken away?
8. Suppose you store the new real part as soon as you have it. What does the next line read?
9. What should `print` give when the imaginary part is negative? Show `whole-run` and step through every call.

## Traps

- **Adding both real products.** Ask: "What is i times i?" Let them run `times-i`, where the real part should be −3.
- **Storing the real part too soon.** Ask what the object holds when the second line runs. Let them run `times-i`: the imaginary part comes out as −3 instead of 2.
- **Moving the minus sign in front of the i.** Ask them to read the format again, word by word. Let them run `ctor-only`, which should print `7 + i-2`.

## Prerequisites

- A class that keeps values between calls.
- A complex number has a real part and an imaginary part, and i times i is −1.
- Multiplying out two brackets.
