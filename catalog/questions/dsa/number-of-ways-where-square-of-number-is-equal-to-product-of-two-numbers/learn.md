## Pattern

Hash map counting: count the pairs of one array by their product, then look up each square of the other array.

## Key insight

The products of one array's pairs don't depend on which number is being squared. So multiply each pair once and count how many pairs give each product. After that, one lookup tells each number how many triplets it makes.

## Questions that lead there

1. Show `question`. How would you count the triplets with no cleverness at all?
2. With 1,000 numbers in each array, about how many checks is that?
3. Take 10 from the first array, then 40. Which multiplications do you do both times?
4. For one square, do you need to know which pairs match it, or only how many?
5. So what could you write down about the pairs before you square anything?
6. Show `count-then-look`, then step through the first turn. What happens when 100 turns up a second time?
7. What does one lookup for 40 rule out?
8. What must change to count the second kind? Step through the second turn. Why does the table start again, empty?
9. Both 20s are squared. Why does each one add to the total?
10. Where should k start? Show `self-pair`, then step through it.

## Traps

- **Pairing a position with itself.** Ask: "Can one 2 supply both numbers of the pair?" Let them run `self-pair-trap`.
- **Counting only one kind.** Ask: "Which array have you taken pairs from so far?" Let them run `second-kind-only`.
- **Remembering only that a product exists.** Ask: "What if two pairs give the same product?" Let them run `example-1`.
- **A product too big for 32 bits.** In C++ or Java, ask: "How large can two of these numbers multiply to?" Widening only the products, or only the squares, fails `square-of-the-limit`. Leaving both narrow makes a false match in `wide-random`.

## Prerequisites

- Looping over every pair of positions in an array.
- Counting with a dictionary or hash map.
