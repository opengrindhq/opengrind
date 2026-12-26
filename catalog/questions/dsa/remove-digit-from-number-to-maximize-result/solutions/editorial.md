## Try every removal

The digit can appear many times, and it isn't clear which copy to give up. The plain way is to try them all.

Take out each copy in turn and keep the largest result. Every result has the same length. So the first place where two results differ decides which number is larger, and comparing them as text is safe.

The picture below tries every 2 in `21242`. Watch which digit moves into the gap.

<figure data-figure="every-result"></figure>

Taking out the first copy gives 1242, and taking out the last gives 2124. Both lose to the copy in the middle. So neither "always the first" nor "always the last" can be the rule.

### Cost

There can be `n` copies, and each result takes O(n) to build and compare. That is O(n²) time, with O(n) space for the results. At 100 digits this is about ten thousand steps, which is fast enough.

## Remove the first rise, else the last

When a copy goes, the next digit moves into its place. If that digit is bigger, the number gains at that place. If it is smaller, the number loses there. So we don't need to build the results: one look at the next digit is enough.

Call a copy with a bigger digit right after it a rise. Scan from the left, and take out the first rise. The picture below runs this on the same number.

<figure data-figure="first-gain"></figure>

### Why the first rise wins

Compare it with a later copy. Taking out the later one keeps `digit` at the rise's place. Taking out the rise puts a bigger digit there, and everything before it is the same.

Now compare it with an earlier copy. That one is not a rise, so look past any equal digits after it. If the next different digit is smaller, the number loses at the place it moves into. If there is none before the rise, as in `5559`, both removals leave the same number.

### When there is no rise

Then no removal can gain anything, and we want the one that costs least. The picture below shows the third example, `3303`.

<figure data-figure="no-gain"></figure>

Taking out an earlier copy moves an equal or smaller digit forward. Taking out the last copy leaves every earlier place as it was. So the last copy is never worse.

The tempting slip is to fall back to the first copy. On `535` that leaves 35, but taking out the last 5 leaves 53.

Another slip is to read past the end. A copy in the final place has no next digit, so check that one exists before comparing.

### Cost

The scan looks at each digit once and does a fixed amount of work there. Building the answer copies the string once. That is O(n) time, down from O(n²). The space is O(n), for the answer itself.
