def most_expensive_per_category(categories: list[str], names: list[str], prices: list[int]) -> list[list[str]]:
    # Wrong on purpose: each product overwrites its category, so the last one wins.
    last = {}
    for i, category in enumerate(categories):
        last[category] = i
    return [[category, names[i], str(prices[i])] for category, i in last.items()]
