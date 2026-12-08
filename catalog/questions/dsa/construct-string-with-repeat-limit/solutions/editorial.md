## Write the largest letter, break each run with one smaller letter

Keep a count of each letter. Start with the largest letter that still has copies, and write as many of it as the limit allows. Starting with the largest letter makes the answer as large as possible at its front.

If copies of that letter are left, the run must be broken before it can continue. Write one copy of the largest smaller letter that still has copies. One letter is always enough, because the largest letter can start a new run straight after it. Then go back to the largest letter. If no smaller letter is left, stop.

Walk through `zzzyxa` with a limit of 2. The counts are z = 3, y = 1, x = 1 and a = 1.

- The largest letter is z, with 3 copies. Write 2: `zz`. One z is left, so write one break letter, the largest smaller one, which is y: `zzy`.
- z has one copy left. Write it: `zzyz`. No z is left.
- Then x: `zzyzx`, and then a: `zzyzxa`.

The answer is `zzyzxa`.

Each step writes at least one letter, and the search for the next letter looks at no more than 26 positions. That gives O(n) time, and O(1) space for the 26 counts.
