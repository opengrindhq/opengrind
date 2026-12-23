You have some sticks. `sticks[i]` is the length of one stick, and lengths can repeat.

You can join any two sticks into one longer stick. A join costs the sum of the two lengths, and the new stick is that long. It can be joined again.

Keep joining until one stick is left. Return the smallest total cost. If you start with one stick, the cost is 0.

The picture below shows the sticks of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sticks.length <= 10,000`
- `1 <= sticks[i] <= 10,000`
