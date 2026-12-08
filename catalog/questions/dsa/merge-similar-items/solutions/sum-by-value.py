def merge_similar_items(items1: list[list[int]], items2: list[list[int]]) -> list[list[int]]:
    totals = {}
    for value, weight in items1 + items2:
        totals[value] = totals.get(value, 0) + weight
    return [[value, totals[value]] for value in sorted(totals)]
