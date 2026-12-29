def merge_similar_items(items1: list[list[int]], items2: list[list[int]]) -> list[list[int]]:
    items = items1 + items2
    totals = {}
    for value, weight in items:
        before = totals.get(value, 0)
        total = before + weight
        totals[value] = total
    order = sorted(totals)
    result = []
    for key in order:
        kept = totals[key]
        result.append([key, kept])
    return result
