## Draw until the value is free

Draw a random value from 0 to n - 1. If it is blacklisted, draw again. The first free value is returned. Each free value is equally likely on every draw, so the answer is uniform. The cost is in the redraws: with almost every value blacklisted, a pick may need about n draws, and with 20,000 picks that is far too slow. Space is O(blacklist_size) for the set.

## Draw from the free range and remap the blacklisted values

Let k be the blacklist size, so there are n - k free values. Draw from 0 to n - k - 1 instead. Some of those draws land on blacklisted values, and the free values above n - k - 1 are exactly enough to take their place.

When the object is built, list the free values at or above n - k in increasing order. Pair them with the blacklisted values below n - k, one each. Each pick draws once, and if the draw is a blacklisted value, it returns the paired free value instead. Every free value is hit by exactly one draw, so each is equally likely. Build time is O(k), each pick is O(1).

Walkthrough on example 1, with n = 6 and blacklist [1, 4]. The range size is 6 - 2 = 4, so draws come from 0 to 3. The blacklisted values below 4 are just 1. The free values at or above 4 are 5, since 4 is blacklisted. So the table sends 1 to 5. The draws 0, 1, 2 and 3 return 0, 5, 2 and 3, each with probability 1/4.
