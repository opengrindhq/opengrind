## Pattern

Count what each item adds to the total, so the events never have to be replayed in order.

## Key insight

A moving car crashes at most once, and then it adds exactly 1. Only the cars that drive off at the two ends never crash, so the answer is the number of moving cars between them.

## Questions that lead there

1. Show `question`. Which neighbours will crash, and how much does each of those crashes add?
2. How would you find the total by playing it out? Show `replay`, then step through it.
3. Why does car 4 have to wait for the second pass?
4. With 50,000 cars moving right and then 50,000 moving left, how many passes is that?
5. How many times can one car crash?
6. A head-on crash adds 2 and has two moving cars. A crash into a stopped car adds 1. So what does each moving car add?
7. Which moving cars never crash at all?
8. After you drop those, what do you know about the last car that is left? What does that mean for any car moving right?
9. What is left to count? Show `middle`, then step through it.

## Traps

- **Trimming only the left end.** Ask: "Can the cars at the right end that move right ever meet anything?" Let them run `right-edge-trap`.
- **Counting every moving car.** Ask which cars drive away from everything. Let them run `left-edge-trap`.
- **Counting stopped cars too.** Ask who already counted that crash. Let them run `far-apart`.
- **Dropping every car that moves left, not only those at the end.** Ask what a stopped car does to a car moving toward it. Let them run `pile-up`.
- **Replaying with one pass only.** Ask what happens to a car whose neighbour has just stopped. Let them run `example-4`.

## Prerequisites

- Walking over a string from both ends.
- Counting with one loop.
