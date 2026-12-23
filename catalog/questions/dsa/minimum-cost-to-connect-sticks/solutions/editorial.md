## Sort, then join the two shortest

The number of joins is fixed: `n` sticks always need `n - 1`. Only the order is ours to choose, so why would the order change the cost?

Try joining the sticks in the order given. The picture below does that on the fourth example, `sticks = [8, 4, 7, 2, 5]`. Watch the 8.

<figure data-figure="paid-again"></figure>

A stick is not paid for once. It is paid for in its own join, and again each time the piece it is in gets joined. The 8 was paid for four times.

So the sticks that are paid for most often should be the shortest ones. The next picture shows why that can't go wrong. It draws a plan as a tree, with the first join at the bottom.

<figure data-figure="swap"></figure>

This works on any plan. Some two sticks sit at the bottom, under the most joins. Trade them for the two shortest sticks, and the total stays the same or falls. So some best plan joins the two shortest first.

After that join we have one stick fewer and the same question again. So we join the two shortest every time.

The simplest way to find them is to sort the pile each round. Take the first two, and put the joined stick back.

<figure data-figure="sort-again"></figure>

This gives the right answer, 58. But each round adds only one new stick, yet sorts them all. There are `n - 1` rounds and a sort costs up to O(n log n), so the total is O(n² log n) time. The sorted copy takes O(n) space.

## Keep the sticks in a min-heap

A round needs only the two shortest sticks. It never asks how the others are ordered.

So we want a pile that hands over its shortest stick and takes in a new one, both cheaply. That is a **min-heap**, also called a priority queue. Its smallest item is always in front.

1. Put every stick in the heap.
2. Take out the front stick twice. These are the two shortest.
3. Add their sum to the total, and push the sum back as a new stick.
4. Repeat while the heap has at least two sticks.

In the picture below, watch the third join. The 11 is in the heap, but 7 and 8 are shorter, so they are joined with each other. The 11 waits.

<figure data-figure="shortest-on-top"></figure>

A choice that takes the best-looking step each time is called greedy. This greedy choice, joining the two smallest, is also how Huffman coding builds its tree.

### Where it goes wrong

- **Sorting only once.** Sort the fourth example and join from left to right, and you pay 6 + 11 + 18 + 26 = 61. The joined 11 was no longer one of the two shortest. It has to go back among the others.
- **Joining the two longest.** On `sticks = [1, 2, 3, 4]` that costs 26, but the answer is 19. The long sticks are paid for in every join.
- **Dropping the joined stick.** On `sticks = [5, 2, 9]`, if the 7 never goes back, the 9 has nothing to join and the total stops at 7. The answer is 23.

### Cost

There are `n - 1` joins. Each one takes two sticks out and puts one back, and each of those costs O(log n). Filling the heap costs no more than O(n log n). So the time is O(n log n), and the heap takes O(n) space.
