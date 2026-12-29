Two lists, `males` and `females`, have the same length. Each entry describes one penguin, by its height and the dance partner it wants:

- A positive entry `h` is a penguin `h` tall who wants a strictly taller partner.
- A negative entry `-h` is a penguin `h` tall who wants a strictly shorter partner.

A male and a female can pair only if both get what they want. Each penguin joins at most one pair. Heights may repeat.

<figure data-figure="question"></figure>

Return the largest number of pairs that can be made. If no pair is possible, return `0`.

## Constraints

- `1 <= males.length == females.length <= 10^5`
- `-10^4 <= males[i], females[i] <= 10^4`
- No entry is `0`.
