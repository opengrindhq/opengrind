## Check every number up to n

Go through each number from 1 to n. A number is confusing when every digit can be turned and the turned number differs from the number. Turning means reading the digits in reverse order and turning each one, then reading the result as a number, which drops leading zeros.

This is correct and easy to write. For a billion numbers it is far too slow: O(n log n) time, O(1) space.

## Build only the numbers made of turnable digits

Only 0, 1, 6, 8 and 9 can appear in a confusing number. Grow numbers digit by digit from those, and never add a digit that takes the number past n. Each number that is reached gets the same turn check.

The count of such numbers is still in the millions for n near a billion, so this is faster than the first approach but still too slow. Its time is O(V log n), where V is how many numbers up to n use only those five digits. Space is O(V) for the pending numbers.

## Count by digits and remove the turn-to-itself numbers

Count every number from 1 to n that uses only the five turnable digits, without listing them. Walk the digits of n from the left. At each place, every smaller turnable digit gives a block of numbers whose remaining places can be any of the five. Once a digit of n is not turnable, stop.

Then remove the turnable numbers that read the same upside down. Those are the numbers whose digits mirror each other: a first digit that turns into the last digit, and so on inward. They are few, so generate them by length and count the ones up to n.

On `n = 10`, the turnable numbers are 1, 6, 8, 9 and 10: five of them. The mirror numbers are 1 and 8, so two come off. The answer is 3: 6, 9 and 10, since 10 turns into 01, which is 1.

The time is O(5^(d/2)) for d digits, which is a few thousand steps for n up to a billion. Space is the same order for the mirror numbers.
