## Sort, then take the numbers two at a time

The rules are simple to follow by hand. The two things to get right are finding the smallest number left, again and again, and putting each round into `arr` in the right order.

### Playing the game as written

The direct way is to copy the rules. Look through the whole list for the smallest number, remove it for Alice, then look again for Bob. Put Bob's number into `arr`, then Alice's.

That is correct. Its cost is all the looking. With 100 numbers, the first pick looks at 100, the second at 99, and so on down to 1. That adds up to 5,050 looks. In general it is O(n²) time.

### Line the numbers up once

Every search asks the same question: which number left is the smallest? Sort the numbers once, from smallest to largest, and the answer is always the next one in line.

So no pick needs a search. Each round uses the next two numbers. The first is Alice's, because she picks first, and the second is Bob's.

The picture below runs this on the first example. Watch the colours: in line, each round is blue then orange. In `arr` it is orange then blue, because Bob's number goes in first.

<figure data-figure="rounds"></figure>

With at most 100 numbers, both ways are quick. Here the sort mostly buys shorter code: one loop, and nothing to remove from the list.

### Why it's correct

Picks come only from the front of the line. So the numbers already removed are exactly the ones before the next position. No number after that position is smaller, so the next in line is the smallest left. That holds for Alice's pick, and then again for Bob's.

Equal numbers change nothing. If two numbers tie for smallest, they stand side by side, and removing either one gives the same `arr`. On `nums = [7, 7]`, both picks are 7, so `arr` is `[7, 7]`.

The length is even, so Bob always has a number to remove. The loop never reads past the end.

### The traps

**Putting Alice's number in first.** She picks first, so it feels natural to put her number in first. The rules say the opposite. The picture below makes that mistake on the same numbers.

<figure data-figure="alice-first"></figure>

**Returning the sorted list.** The wrong `arr` above is simply the sorted list, so this is the same mistake. On `nums = [1, 2, 3, 4]` it returns `[1, 2, 3, 4]`, but the answer is `[2, 1, 4, 3]`.

Both mistakes pass when the two numbers in every round are equal, as in `[7, 7]`. Test with two different numbers, such as `[1, 2]`. The answer there is `[2, 1]`.

### Cost

Sorting takes O(n log n) time, and the loop after it takes O(n). So the total is O(n log n) time. The sorted copy and `arr` each hold n numbers, so the space is O(n).
