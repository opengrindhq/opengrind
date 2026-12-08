def distribute_candies(candy_type):
    ordered = sorted(candy_type)
    types = 1 + sum(1 for i in range(1, len(ordered)) if ordered[i] != ordered[i - 1])
    return min(types, len(candy_type) // 2)
