## Try every pair

Take each pair of spots `i < j` and score it: `values[i] + values[j] + i - j`. Keep the highest score. This is correct and easy to check, but a route of 50,000 spots has about 1.25 billion pairs, so O(n²) time is far too slow for the largest routes. Space is O(1).

## Carry the best earlier spot along the route

Split the score into two parts. The part `values[i] + i` depends only on the earlier spot. The part `values[j] - j` depends only on the later spot. So for each later spot `j`, the best pair with it uses the largest `values[i] + i` among the spots before it.

Walk the route from left to right and keep that largest value as you go. For each spot `j`, score it as `best + values[j] - j`, keep the highest score, and then fold `values[j] + j` into the best value, ready for the spots after it.

Walkthrough on `values = [3, 9, 4, 7]`. Spot 0 gives `3 + 0 = 3`. Spot 1 (rating 9) can pair with spot 0 for `3 + 9 - 1 = 11`. Then the best earlier value becomes `max(3, 9 + 1) = 10`. Spot 2 (rating 4) scores `10 + 4 - 2 = 12`, and the best value stays 10. Spot 3 (rating 7) scores `10 + 7 - 3 = 14`, the highest so far. The answer is 14, from spots 1 and 3.

Time is O(n): one pass over the spots. Space is O(1), since only the best value and the answer are kept.
