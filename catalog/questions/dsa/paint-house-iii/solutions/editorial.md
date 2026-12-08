## Enumerate every painting

Paint the houses from left to right, trying every colour for each unpainted house. At the end, count the neighborhoods, and keep the cheapest painting that has exactly the target. Every painting is checked, so the answer is right. But with 20 colours and 100 unpainted houses there are 20 to the power 100 paintings. The time is O(n^m), and only tiny rows finish.

## Table of cheapest costs by last colour and run count

What matters about the houses painted so far is two things: the colour of the last house, and how many neighborhoods there are. Keep the cheapest cost for each pair. You do not need the paintings themselves.

To add the next house in colour `c`, there are two ways to reach a pair. If the previous house was also colour `c`, the count stays the same. If it was another colour, the count goes up by one, so take the cheapest entry with one fewer neighborhood, skipping colour `c`. Add the new house's price to whichever is cheaper. Painted houses have only one allowed colour, and their price is zero.

On the first example, `houses = [0, 0, 0]`, `cost = [[4, 1], [2, 9], [3, 3]]`, target 2. After the first house, colour 2 with one neighborhood costs 1. After the second, colour 1 with two neighborhoods can start a new run after colour 2: 1 + 2 = 3. After the third, colour 1 continues that run: 3 + 3 = 6, with two neighborhoods. That is the answer.

The table has n × target entries per house. For each count, find the cheapest previous colour once, and keep the next cheapest for the case where that colour is the same. Each entry then takes constant time: O(m × target × n) time, O(n × target) space.
