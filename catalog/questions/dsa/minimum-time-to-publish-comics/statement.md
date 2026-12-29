You have `comics` comic books to publish. Each one is printed first, then bound.

<figure data-figure="question"></figure>

- **Printing.** There are `printing.length` printing machines. Machine `i` takes `printing[i]` minutes to print one comic.
- **Binding.** There are `binders` binding machines. Each takes `minutes` minutes to bind one comic.
- **Order.** A comic can be bound only after it is printed. It may wait in between. Moving it between machines takes no time.
- **Machines.** A machine works on one comic at a time. It can start the next one at the minute it finishes the last.

You choose which machines each comic uses. Every machine is free at minute 0.

Return the smallest number of minutes after which every comic can be bound.

## Constraints

- `1 <= comics <= 10^5`
- `1 <= printing.length <= 10^4`
- `1 <= printing[i] <= 10^4`
- `1 <= binders <= 10^4`
- `1 <= minutes <= 10^4`
