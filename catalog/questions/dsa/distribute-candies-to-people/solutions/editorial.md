## Hand out one candy at a time

Walk through the candies one by one. Keep a count of the current gift size, the candies already given in this gift, and the person who is due. Each candy goes to the person due, and once a gift is full, the next person is due and the gift size goes up by one.

This is correct, but it does one step per candy. With a billion candies that is far too slow. It is O(candies) time and O(num_people) space.

## Hand out gift by gift

Count gifts instead of candies. Each step gives a whole gift at once: the gift size, or whatever is left if that is less. Then the gift size goes up by one and the next person is due, wrapping back to the front of the row.

Take `candies = 12` and `num_people = 2`. The gifts go 1 to person 0, 2 to person 1, 3 to person 0 and 4 to person 1. That is 10 candies, leaving 2. The next gift would be 5, but only 2 are left, so person 0 gets 2. Person 0 ends with 6 and person 1 ends with 6.

The gifts grow, so the total after `k` gifts is about `k * k / 2`. A billion candies need only about 45,000 gifts. The time is O(sqrt(candies)), and the space is O(num_people) for the answer.
