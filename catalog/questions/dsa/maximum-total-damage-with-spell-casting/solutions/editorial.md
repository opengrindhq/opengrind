## Try every set of damages

Group the spells by damage, since spells with the same damage never block each other. Then go through every subset of the distinct damages. Keep the subsets where each pair of neighbouring damages is at least three apart, and return the largest total.

This is correct. But with many distinct damages the number of subsets doubles with each one, so the time is O(2^d · d). With 100,000 spells there can be that many distinct damages, and no test with that many can finish.

## Look back at every compatible earlier damage

Sort the distinct damages and keep best[i], the best total using only the first i of them. For a damage v at position i, the choice is either to skip it, which gives best[i-1], or to cast it. Casting it means adding its total to the best total from damages at least three lower.

Scanning every earlier damage to find that best total gives O(d^2) time. That is still too slow for large lists.

## Binary search for the last compatible damage

The best total from earlier damages never shrinks as more of them are allowed. So the best total from the damages at most v - 3 is just best at the last such position. A binary search finds that position in O(log d) time.

Take the second example, `[10, 12, 13, 13, 13]`. The distinct damages are 10, 12 and 13, with totals 10, 12 and 39. After 10, the best is 10. The damage 12 is only two above 10, so it cannot go with it, and the best stays at max(10, 12) = 12. For 13, the damages at most 10 are compatible, and best there is 10. So casting 13 gives 10 + 39 = 49, which beats 12.

Time is O(d log d), dominated by sorting the distinct damages. Space is O(d). The totals can reach 10^14, so use a 64-bit integer.
