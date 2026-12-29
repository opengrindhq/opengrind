## Try every earlier start

A long jump covers many places, but it is stuck with the number it left from. A short jump may reach a larger number, or a smaller one. We can't tell from one jump alone where to stop.

So ask a smaller question for each index: what is the best score for reaching it? The last jump to index `j` started at some earlier index `i`. The walk up to `i` should be the best one too. That gives a total for each start:

`best[i] + (j - i) * nums[i]`

Keep the largest. Building each answer from saved earlier ones is called dynamic programming.

The picture below fills in the best scores for the second example. Each row of the grid holds the totals for one landing.

<figure data-figure="every-start"></figure>

The last best score, 14, is the answer. It is correct, because every start is tried for every landing. But each landing looks back at all the indices before it. For 100,000 numbers that is about 5 billion totals: O(n²) time, and O(n) space for the saved scores.

## Pay each step with the running maximum

Cut a jump into single steps, each from one index to the next. A jump of 4 places that leaves a 3 scores 12. That is the same as 4 single steps, each paid 3.

Now every plan has the same `n - 1` single steps. Plans differ only in what each step is paid. The picture below compares three plans for the second example.

<figure data-figure="split"></figure>

A step is always paid by the last index we stopped at. That index is at or before the place the step leaves. So no step can be paid more than the largest number seen so far.

Can every step get that much at once? Yes: stop only where the number is larger than all before it, then jump from there. This largest number so far is called the running maximum.

The picture below scans the example once. Watch the grid: each number that has been beaten is crossed out in every later row.

<figure data-figure="pay-each-step"></figure>

The triangle has the same ten boxes as before. This time we never go back to an old one. Each step compares the new number with the best so far, and keeps the larger.

### Why the total can be reached

No total can be higher, because every step already gets the most it could be paid.

A real walk also reaches it. Once a number is beaten, it never pays again. (On a tie, let the earlier one keep paying.) So the steps paid by one number sit together, and the first of them leaves from that number's own index. Together they are one jump. Here the 3 pays for the jump from index 0 to 2, and the 4 for the jump from 2 to 4.

### Where it goes wrong

The last number never pays, because no step leaves the last index. Stop the loop one index early. On `nums = [2, 5, 1]`, a loop over all three numbers adds another 5 and returns 12. The answer is 7.

Update the maximum before adding it, since a step may be paid by the index it leaves. Adding first returns 2 on the same array.

The total can also pass 9 billion, so use a 64-bit integer where the language has a fixed size.

### Cost

Each index is read once, with one comparison and one addition. That is O(n) time. Only the largest number and the total are kept, so it is O(1) space.
