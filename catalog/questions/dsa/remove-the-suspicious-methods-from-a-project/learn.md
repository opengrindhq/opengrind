## Pattern

Reachability in a directed graph, then one pass over the edges. Methods are nodes and calls are arrows. Mark everything the bug leads to, then look for an arrow that comes in from outside.

## Key insight

Once the whole group is marked, two lookups tell where any call starts and ends. Only a call that starts outside the group and ends inside it blocks the cut.

## Questions that lead there

1. Show `question`. Method 1 has the bug. Which other methods does that make suspicious?
2. Is method 0 suspicious? What about a method that calls the buggy one?
3. How would you find the group by sweeping over the list of calls? How many sweeps could that take?
4. After we have read a method's calls once, is there any reason to read them again?
5. So what do we need to write down? Show `mark-group` at its start, then step through it.
6. What happens when a call leads to a method that is marked already? Why must we skip it?
7. The stack is empty. How do we know no suspicious method is missing?
8. Now take any call. Where can it start, and where can it end? Which of those cases blocks the cut?
9. Show `check-calls` and step through it. Then show `outside-call`. Which call stops the cut, and what do we return?
10. Could we check only the calls into the buggy method? Show `only-the-bug` and step through it.

## Traps

- **Checking only the calls into the buggy method.** Ask: "Who else calls the methods it depends on?" Let them run `outside-call-to-helper`.
- **Marking only the methods the bug calls directly.** Ask what those methods call in turn. Let them run `chain-cut`.
- **Following the calls backwards.** A method that calls the bug is not suspicious because of it. Let them run `bug-calls-out`.
- **Not skipping marked methods.** Ask what happens when the calls lead round in a circle. Let them run `loop-back`.
- **Searching by recursion.** Ask: "How deep could the calls go?" A chain of all the methods is 100,000 deep, far past Python's default limit. No test here is sure to catch it, so talk it through.

## Prerequisites

- Graphs as lists of neighbours, with arrows that go one way.
- A stack, and a list of true and false values to mark what has been seen.
