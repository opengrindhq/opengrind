## Try every set of dividers

A corridor of 100,000 positions can have an enormous number of splits. We need to count them without building them.

Start with the way that does build them. There are `n - 1` gaps between neighbours, and each has a divider or has none. Try every set of dividers. Keep the ones where each section holds exactly two seats.

The picture below tries all eight sets for `SSSS`. Watch the seats in each section: only one set gives every section two.

<figure data-figure="every-set"></figure>

This is correct, because no set is skipped. But every extra position doubles the number of sets. That is O(2^n · n) time and O(n) space, so it only works for very short corridors.

## Multiply the choices in each gap

Most of those sets never had a chance. Read the seats from the left. The first section must take seats one and two, the next must take seats three and four, and so on. Which seats share a section is already decided.

So a divider can only go between a seat that closes one section and the seat that opens the next. Exactly one must stand there. If that gap holds `p` plants, the divider goes before all of them or after any one of them. That is `p + 1` places.

Moving a divider inside its gap only passes plants from one section to the other. No section gains or loses a seat, so the other gaps keep all their places. The picture below shows this on the last example.

<figure data-figure="two-gaps"></figure>

Separate choices multiply, so the answer is the product of `p + 1` over the gaps between sections. This is called the multiplication principle.

One walk finds that product. Count the seats, and the plants since the last seat. When a seat arrives and the count so far is even and not zero, that seat opens a new section. Multiply by the places in the gap just passed. In the picture below, watch which plants end up under a brace.

<figure data-figure="walk"></figure>

The plant between seats one and two never counts. It lies inside a section, where a divider would leave one seat alone. Plants before the first seat or after the last one never count either.

### When there is no way

Sections use up seats two at a time. With an odd number of seats, the last section is one short. The walk can't see that from the product, so check the seat count at the end.

<figure data-figure="odd-seat"></figure>

A corridor with no seats also returns 0. The product would say 1 there, because no gap ever changed it.

### The trap: a gap with no plants

It is easy to multiply by the plants instead of the places. The picture below runs that mistake on `SSSS`, the test `touching-sections`.

<figure data-figure="touching"></figure>

### Cost

Each position is read once, with constant work, so this is O(n) time. We keep two counters and the product, so it is O(1) space.

The product grows very fast. Take it modulo 10^9 + 7 after every multiplication, in a 64-bit integer where the language has fixed sizes.
