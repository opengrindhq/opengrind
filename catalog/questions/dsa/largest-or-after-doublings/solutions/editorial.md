## Recompute the other numbers' OR for each choice

There are `k` doublings, and they can be shared out in a huge number of ways. Which ways are worth trying?

Write the numbers in binary. Doubling a number moves each of its bits one place left. The picture below tries four ways on the first example, `nums = [4, 2]` and `k = 2`. Watch the top bit, the leftmost 1 of the OR.

<figure data-figure="top-bit"></figure>

A high place is worth more than all the places below it together. So the top bit must climb as far as it can. It starts in a longest number, one with the most binary digits. The highest place within reach is `k` places above that top bit. Only a longest number that gets all `k` doublings reaches it. Split the doublings, or hold one back, and every number stays below it. So every doubling goes to one number.

Which number? Several can tie for the longest, so try each one. Double it `k` times, which is a shift left by `k`. Then OR it with the other numbers, which stay as they were. Call the result its candidate. The answer is the largest candidate.

The picture below does this on `nums = [5, 3, 1]` and `k = 1`.

<figure data-figure="each-choice"></figure>

Each turn reads the whole list to OR the others. That is O(n²) time and O(1) space. For 100,000 numbers it is 10 billion reads, which is too slow.

## Reuse stored ORs instead of reading the list again

The others are the numbers before this one and the numbers after it. Each side's OR grows by one number at a time, so it never has to start again.

First walk back from the end and fill `suffix`, where `suffix[i]` is the OR of everything from `i` on. Then walk forward and keep `prefix`, the OR of everything before `i`. The others OR to `prefix | suffix[i + 1]`.

In the picture below, watch the two orange boxes. They replace the second read of the list. The code keeps `prefix` as one number, and the boxes show what it was at each `i`.

<figure data-figure="both-sides"></figure>

### Why it is correct

Each turn gets the same OR of the others as before, so the candidates are the same. One of them is the best way, because the best way gives every doubling to one number.

The number in hand must stay out of both ORs. Its bits have moved, so its old bits no longer count. On `nums = [4, 2]` with `k = 2`, leaving the old 4 in gives 22 instead of 18.

It is tempting to skip the search and double the largest number. The picture below shows `nums = [6, 5]` and `k = 1`, where that fails.

<figure data-figure="largest-first"></figure>

Both top bits reach the same place, so the places below decide. Doubling the 6 takes away the only bit in the 2s place.

### Cost

Two walks of the list take O(n) time. The `suffix` list takes O(n) space.

A number near 10⁹ shifted by 15 passes 32 bits. Shift a 64-bit value in C++ and Java, and a `BigInt` in JavaScript.
