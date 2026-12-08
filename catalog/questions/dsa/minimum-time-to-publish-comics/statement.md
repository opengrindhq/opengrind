There are `comics` comic books to publish. You have printing machines and binding machines. `printing[i]` is the number of minutes printing machine `i` takes to print one comic. There are `binders` binding machines, and each one takes `minutes` minutes to bind one comic.

Each comic goes through two steps, in order. It is printed on one printing machine. Once printing is finished, it is bound on one binding machine. A machine handles one comic at a time, and it can start the next comic as soon as the previous one leaves it. Moving a comic from one machine to another takes no time.

Return the minimum total time, in minutes, until every comic has been bound.

## Constraints

- `1 <= comics <= 10^5`
- `1 <= printing.length <= 10^4`
- `1 <= printing[i] <= 10^4`
- `1 <= binders <= 10^4`
- `1 <= minutes <= 10^4`
