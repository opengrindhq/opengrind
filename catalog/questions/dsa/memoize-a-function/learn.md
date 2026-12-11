## Pattern

Memoization: keep each result of a pure function so the same arguments are never worked out twice. It is the top-down form of dynamic programming.

## Key insight

The wrapper keeps a map from the whole argument list to the result, checks it before running the function and fills it after. The cache only helps the inner steps if they go through it too, so Fibonacci's own recursive calls must ask the wrapper, not the bare function. Then each value from 0 to n runs once over the object's whole life, and every later request is a lookup.

## Questions that lead there

1. Write fib the plain recursive way. How many times does it work out fib(2) inside fib(6)?
2. The function is pure. Once you know fib(4), can that answer ever change?
3. What could you keep between calls so a repeated request costs almost nothing?
4. You keep the answer of each `call`. When fib(8) needs fib(7) and fib(6), where do those requests go?
5. How do you tell "not stored yet" from "stored, and the result is 0"?
6. If the function took two arguments, what would the key be so that f(1, 2) and f(2, 1) stay apart?

## Traps

- **Truth test instead of a membership test.** They write "if the cache gives a value, return it", and fib(0) is 0. Ask what the check does when the stored result is 0. Run `zero-asked-twice`, then `zero-after-warm`.
- **The cache lives inside call.** It is made fresh each time, so one call looks right. Ask where the cache is when the next call starts. Run `repeat-same-n`.
- **Only the top-level answer is cached.** The inner recursion calls itself directly and recomputes small values again and again. Ask whether fib(8) asks the cache for fib(7). Run `larger-after-smaller`.
- **Deep recursion.** A recursive Python answer at n of 1000 passes the default recursion limit. Ask how deep the stack gets on a fresh object. Run `max-n-twice`.

## Prerequisites

- Recursion and base cases.
- A dictionary or map: insert, membership test, read.
- Why reducing modulo a number after each addition keeps values small.
