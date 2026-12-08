## Try every jump from every state

A state is a stone and the length of the last jump that reached it. From each state, try the three lengths the rules allow, and move to any stone they land on. Stop with yes when the last stone is reached. A stone with no last jump yet starts with a last jump of 0, so the only first jump allowed is 1.

This is correct, because it tries every legal route. But different routes often reach the same stone with the same last jump, and the search works through those again. Each jump has up to three choices, so the number of routes can grow about three-fold with every jump and the time can be O(3ⁿ). This is too slow for the largest inputs.

## For each stone, keep the jump lengths that can land there

Two routes that reach the same stone with the same last jump have the same future. So for each stone, keep the set of last-jump lengths that can land on it. Go through the stones in order. For each length in a stone's set, the three lengths one smaller, equal and one larger lead to a stone further on, if there is one. Add each of those lengths to that stone's set. The answer is yes if the last stone's set is not empty.

Walk through `[0, 1, 3, 4, 6, 9]`. The first stone starts with the length 0. From 0, the length 1 lands on 1, so stone 1 holds {1}. From 1, the length 2 lands on 3, so stone 3 holds {2}. From 3, the length 1 lands on 4, and the length 3 lands on 6, so stone 4 holds {1} and stone 6 holds {3}. From 4, the length 2 lands on 6, so stone 6 holds {2, 3}. From 6, the length 3 lands on 9, so stone 9 holds {3}. The set for 9 is not empty, so the answer is yes.

Each stone's set is handled once, and each length in it adds at most three entries. A jump that lands on a stone with last length `k` covers at least 1 + 2 + ... + k units, so the set on any stone holds about the square root of twice its position, and never more than the number of stones before it. The time is O(n²) in the worst case, and the space is the same.
