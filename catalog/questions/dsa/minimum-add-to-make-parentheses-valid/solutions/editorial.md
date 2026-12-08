## Remove matched pairs

Any `()` pair that sits side by side can be removed without changing the answer, because it needs no insertion. Keep removing such pairs until none are left. What remains has no `(` directly followed by `)`, so it is some closing brackets followed by some opening brackets. Each closing bracket needs an opening bracket inserted before it, and each opening bracket needs a closing bracket inserted after it. The answer is the length of what remains.

Each removal scans the string, and there can be up to 500 removals: O(n²) time, O(n) space. At 1000 brackets this is small, so it is fast enough here.

## Running balance

Walk the string once. Keep a count of opening brackets still waiting for a partner. An opening bracket adds one to the count. A closing bracket takes one from the count if there is one. If nothing is waiting, the closing bracket needs an inserted opening bracket, so add one to the insertions.

At the end, every opening bracket still waiting needs an inserted closing bracket. The answer is the insertions plus the waiting count: O(n) time, O(1) space.

Take `)()(`. The first `)` finds nothing waiting, so insertions is 1. The `(` makes the count 1. The `)` takes it back to 0. The last `(` makes the count 1. At the end, insertions 1 plus waiting 1 gives 2.
