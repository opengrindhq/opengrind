## Hash set of types

Only two things matter: how many different types the bag holds, and how many candies the child may eat. Put every type into a hash set. Duplicates are dropped, so the set's size is the number of types. The child may eat half the candies, so the answer is the smaller of those two numbers.

On the first example, `[5, 5, 8, 1, 8, 3]`, the set holds 5, 8, 1 and 3, which is four types. Half of six candies is three. The smaller number is 3, so the answer is 3.

Time is O(n), since each type is added to the set once. Space is O(n) in the worst case, when every candy has its own type.

## Sort, then count the changes

If you do not want a hash set, sort the types first. Equal types then sit next to each other, so the number of types is one more than the number of places where a value differs from the one before it. Take the smaller of that count and half the candies, as before.

On the same example, sorted types are 1, 3, 5, 5, 8, 8. There are three changes, so four types, and the answer is again 3.

Sorting costs O(n log n) time and O(n) space. With at most 10,000 candies that is fast enough, so it is a sound answer in an interview.
