## Check the three sides, then count the lengths

A set of three lengths makes a triangle only when each side is shorter than the other two added together. That is three checks, one for each side. If any check fails, the answer is `"none"`. Note that a flat line, where the two short sides add up to exactly the long one, fails too, because it encloses no area.

Once the shape passes, count the different lengths. One length means all three sides match, so the answer is `"equilateral"`. Two lengths means exactly two sides match, so `"isosceles"`. Three lengths means `"scalene"`.

The work is the same for any input: three checks and a count of three values. That is O(1) time and O(1) space.

Walk through the third example, `nums = [6, 8, 10]`. The checks are 6 + 8 = 14 > 10, 6 + 10 = 16 > 8, and 8 + 10 = 18 > 6, so the sides form a triangle. The set of lengths has three values, so the answer is `"scalene"`.
