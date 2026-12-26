## Pattern

Memoization: store each result of a pure function, so the same arguments never run it twice. Used on a recursion like this one, it is the top-down form of dynamic programming.

## Key insight

The wrapper looks in its cache before it runs the function, and fills the cache after. This helps the inner steps only if they go through the wrapper too. Then each number from 0 to n runs once in the object's whole life, and every later request reads a stored result.

## Questions that lead there

1. Show `question`. The second request is for 7. Why does the count go up by 4 and not by 8?
2. Write fib the plain recursive way. Show `direct`, then step through it. What do the orange numbers have in common?
3. The function is pure. Once you know fib(3), can that result ever change?
4. In `direct` the answer for 5 is stored at the end. Why did that not stop the repeats?
5. When fib(5) needs fib(4) and fib(3), whom should it ask?
6. Show `through-wrapper`, then step through it. Where does the count stop, and why does nothing hang under a green number?
7. How do you tell an empty box from a box that holds 0? Show `stored-zero`, then step through it.
8. If the function took two arguments, how would you keep f(1, 2) and f(2, 1) apart?
9. Which boxes are full after a request for n? Could a loop fill them? Show `from-zero`, then step through it.

## Traps

- **Testing the value, not the box.** The code says "if the cache gives a value, return it", and fib(0) is 0. Ask what that test does when the stored result is 0. Let them run `zero-asked-twice`.
- **A new cache in each call.** One call alone looks right. Ask where the cache is when the next call starts. Let them run `repeat-same-n`.
- **Storing only the final answer.** The inner recursion calls itself directly and runs small numbers again and again. Ask whether fib(8) asks the wrapper for fib(7). Let them run `larger-after-smaller`.
- **Filling 0 and 1 every time.** A loop that always fills both boxes counts one run too many when only one base case was asked for. Let them run `zero-alone`.
- **Deep recursion.** A recursive Python answer at n of 1000 passes the default recursion limit. Ask how many calls are waiting at the deepest point. Let them run `max-n-twice`.

## Prerequisites

- Recursion and base cases.
- A dictionary or map: insert, test for a key, read.
- Why taking the remainder after each addition keeps values small.
