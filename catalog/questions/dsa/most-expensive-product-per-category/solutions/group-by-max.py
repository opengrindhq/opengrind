def most_expensive_per_category(categories: list[str], names: list[str], prices: list[int]) -> list[list[str]]:
    best = {}
    for i, category in enumerate(categories):
        if category not in best or prices[i] > prices[best[category]]:
            best[category] = i
    return [[category, names[i], str(prices[i])] for category, i in best.items()]
