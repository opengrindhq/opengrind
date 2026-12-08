## Follow the rule, one subtraction at a time

The rule can be run exactly as written. While both numbers are above 0, subtract the smaller from the larger and count the step. Stop when either number is 0.

This is correct, and it is fast enough here. Each operation takes at least 1 away from the sum of the two numbers, and the sum starts at most 200,000, so there are at most about 200,000 operations. It takes O(num1 + num2) time and O(1) space.

## Count each run at once

A run of subtractions of the same number is a division. If the larger number is at least the smaller, the smaller can be taken away `larger // smaller` times before the larger drops below it. Add that count, keep the leftover (the remainder), and carry on with the new pair.

Take `(7, 2)`. The larger number 7 gives up 2 three times, which is 3 operations, leaving 1. The pair is now `(1, 2)`. The smaller number 1 is taken from 2 twice, which is 2 more operations, leaving 0. Total 5, the same as the first approach.

Each step makes the pair smaller in a fast way, so the loop runs only a few dozen times at most, because the leftover is always less than half of the larger number. The time is O(log(min(num1, num2))), and the space is O(1).
