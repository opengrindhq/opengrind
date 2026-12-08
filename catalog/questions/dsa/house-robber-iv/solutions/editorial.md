## Try every set of houses

List every set of houses the robber could take. Keep the sets that have at least `k` houses and no two neighbours. For each kept set, the capability is its biggest amount. Return the smallest of those. This is correct, but the number of sets doubles with every house, so it only works for a handful of houses: O(2ⁿ · n) time.

## Search the limit, then check greedily

Guess a limit, and ask: if the robber may only rob houses holding at most that much, can they still reach `k` houses? A bigger limit only opens more houses, so once the answer is yes, every bigger limit also gives yes. The smallest limit that works is the answer, and a binary search finds it.

The check is a greedy scan from the left. Whenever the house under the limit is available, rob it and skip the next house. Taking the leftmost choice never costs the robber a house later, so the scan finds the most houses possible under the limit.

On the example `nums = [4, 9, 2, 7]` with `k = 2`, the search runs like this. The range starts at 2 to 9. A limit of 5 lets the scan take houses 0 and 2, so it works and the top moves to 5. A limit of 3 takes only one house, so the bottom moves to 4. A limit of 4 takes houses 0 and 2, so the answer is 4.

Each check is O(n), and the search takes O(log C) checks, where C is the largest amount. The total is O(n log C) time, with O(1) extra space.
