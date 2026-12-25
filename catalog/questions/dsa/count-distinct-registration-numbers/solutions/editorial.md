## Cap the districts, then multiply the parts

Each part of a registration number is easy to count alone. What's hard is knowing which parts are free, and which one can run out.

### Writing every number out

The plain way is to build every registration number and count them. That is correct, since each one is counted once. But at the largest limits there are 676 million of them, and we only want to know how many.

### What one district can issue

Give a district its code, and hold that code fixed. What's left is the series and the four-digit number.

These choices are free: no choice limits another. When choices are free, their counts multiply, so we never write the numbers out. With 2 letters there are 2 × 2 = 4 series.

The picture below uses 2 letters and the digits 1 and 2. Watch the count as the four-digit number gets each new place.

<figure data-figure="one-district"></figure>

With `k` digits, four places give `k × k × k × k` numbers. Only how many digits there are matters, not which ones. A 0 in front is allowed, so 0 is a digit like any other.

### How many districts get a code

Now count the districts. Each one needs a code of its own, and a code is made from the same digits. Two places give only `k × k` codes, so the codes can run out. That is the cap.

The picture below has 5 districts and the same two digits. Watch what happens to the last district.

<figure data-figure="hand-out-codes"></figure>

So `min(districts, k × k)` districts issue numbers. With fewer districts than codes, every district gets one and some codes stay unused. The first example is like that: 3 districts and 4 codes, so 3 × 64 = 192.

### Why it's correct

Different districts have different codes, so no number is counted twice. And we can't do better. Each district has one code, and there are only `k × k` codes, so no plan has more districts issuing numbers. Each one already issues everything that can follow its code.

### Two near-misses

The first multiplies by `districts` and never checks the cap. The picture below runs it on the test `cap-trap`, the same 5 districts.

<figure data-figure="shared-code"></figure>

The second sees that codes can run out, but takes the number of digits for the number of codes. The picture below runs it on the test `code-count-trap`, with 5 districts and 3 digits.

<figure data-figure="digits-as-codes"></figure>

### Cost

The code multiplies a few counts. The loop always has four passes, one for each place. So it takes O(1) time and O(1) space, whatever the input. Writing out up to 676 million numbers becomes about ten small steps.
