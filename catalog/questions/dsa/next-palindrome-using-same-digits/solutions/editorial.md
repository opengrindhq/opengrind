## Try every left half

The answer has to pass three tests at once. It must be a palindrome, use the same digits, and be only just greater than `s`. Rearranging all the digits and checking each result would waste nearly all of the work, because few results are palindromes.

So look at what is free to change. The right half must mirror the left half. If the length is odd, one digit is left in the middle. It is the only digit that appears an odd number of times, so it has no partner and can't move. Only the left half is free.

The simplest way is to make every arrangement of the left half, from smallest to largest. Build the palindrome of each one and stop at the first that is greater than `s`. The picture below does this for `s = "233141332"`.

<figure data-figure="every-half"></figure>

It is correct, because no palindrome with these digits is left out. But a half of 10 different digits already has over three million arrangements. In general a half of `n / 2` digits can have up to `(n / 2)!`, and each takes about `n` steps to build. That is O(n × (n / 2)!) time, and the same space for the list.

## Next arrangement of the left half

The picture shows more than an answer. The palindromes come out in the same order as their halves. Two palindromes with different halves already differ inside the left half, and the first digit that differs decides which is greater.

So the answer comes from the half right after the one in `s`. We can reach that half directly:

1. From the right, find the first digit that is smaller than the one after it. Call its place `i`. This is the furthest right a change can help.
2. From the right again, find the first digit larger than the one at `i`. Swap the two.
3. Reverse the digits after `i`, so they are in their smallest order.

This is called the next permutation. The picture below runs it on the same `s`. The list is there only to show where each step stands.

<figure data-figure="raise-half"></figure>

### Why it lands on the very next half

The digits after `i` never rise, so they are already in their largest order. Nothing greater can be made without changing the digit at `i`. The swap raises that digit as little as possible. Reversing then makes the rest as small as possible. No half fits in between.

Equal digits need care. In step 1, an equal digit is not larger, so keep going left. In step 2, take the copy furthest right. In `2331`, swapping the 2 with the first 3 gives `3231`. Reversing its last three digits gives `3132`, but the next half is `3123`.

### When there is no answer

If the left half never rises, `i` runs off the left end. That half is the last one in the list, so no greater palindrome exists. Return the empty string. This also covers a single digit, and a string of equal digits such as `"0000"`.

### Keep the middle digit out of it

It is tempting to rearrange the first half with the middle digit included. The picture below does that for `s = "13531"`.

<figure data-figure="middle-moves"></figure>

The mirror copies every digit except the one in the middle. Put a different digit there, and the wrong digit gets copied. The result is a palindrome, but not one made from the digits of `s`.

### Cost

Each search walks the left half at most once. So does the reversal. Building the answer takes one more pass, so the time is O(n). The left half and the answer take O(n) space.
