## Try every starting pair, then check the sums

The digits run together, with nothing to show where one number ends. A number could be one digit long, or ten.

The simplest way is to try every way to cut the string. Each gap between two digits is either cut or left alone. For each way, check that every number after the second is the sum of the two before it. The picture below does this for `1212`.

<figure data-figure="every-cut"></figure>

Four digits give 8 ways. Every extra digit doubles that, so n digits give 2ⁿ⁻¹ ways. A string of 35 digits has over 17 billion, which is far too slow.

Most of those ways never had a chance. **Once the first two numbers are chosen, their sum is the third, and every later number follows in the same way.** Call the first two numbers the starting pair. In the picture below, the starting pair is 2 and 5. Watch how the cuts after it are never a choice.

<figure data-figure="next-number"></figure>

This is a search where only the first two choices are free. So we only search for the starting pair. Try each length for the first number, and each length for the second. Leave at least one digit over, because a third number is needed. The picture below tries every starting pair of `1212`.

<figure data-figure="every-pair"></figure>

Three pairs replace the 8 ways to cut. With 35 digits, 561 pairs replace the 17 billion.

One matching sum doesn't settle it. The string `1122` starts with 1 + 1 = 2, but then needs 3 and finds 2. So keep adding until a sum fails or no digit is left. The picture below runs one whole search, on `1101121`.

<figure data-figure="whole-search"></figure>

The pair that works is 1 and 10. Their lengths differ, so code that tries only equal lengths misses it.

### Leading zeros

A number longer than one digit can't start with 0. Both numbers of the starting pair need this check. The picture below shows it on the second number, in `1023`.

<figure data-figure="leading-zero"></figure>

The first number needs it too. In `0235813`, starting with 02 would give 2, 3, 5, 8, 13. The sums need no check, because a sum is never written with a leading zero. The number 0 alone is fine, so `000` is additive: 0 + 0 = 0.

### Why nothing is missed

Any valid cut begins with some starting pair, and the loops try every allowed one. That pair's sums then give exactly the numbers of the cut. In the other direction, we return true only when every sum matched and no digit is left.

A string of one or two digits has no starting pair with a digit left over. The loops find nothing, and the answer is false.

### Very long numbers

A first number may be tried at up to 33 digits. A 64-bit integer holds 18 digits safely, so it would overflow. Python's integers grow as needed. Java and JavaScript use their big integer types, and the C++ code adds the numbers as strings, digit by digit.

### Cost

There are fewer than n² starting pairs. Each sum costs about the digits it uses, and the sums' lengths never shrink. The matching sums of one pair use up different digits, so checking a pair takes at most about n steps. That makes O(n³) time. The numbers held at any moment have about n digits between them, so the space is O(n).
