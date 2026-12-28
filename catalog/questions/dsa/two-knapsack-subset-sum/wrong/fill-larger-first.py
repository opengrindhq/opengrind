def max_packed_weight(arr: list[int], w1: int, w2: int) -> int:
    # Wrong on purpose: fills the larger knapsack as full as it goes, then uses what is left for the other.
    def fill(items: list[int], cap: int) -> list[int]:
        made = {0: []}  # made[s]: items that weigh exactly s together
        for x in items:
            for s in sorted(made, reverse=True):
                if s + x <= cap and s + x not in made:
                    made[s + x] = made[s] + [x]
        return made[max(made)]

    large = fill(arr, max(w1, w2))
    rest = [x for x in arr if x not in large]
    small = fill(rest, min(w1, w2))
    return sum(large) + sum(small)
