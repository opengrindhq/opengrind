def merge_similar_items(items1: list[list[int]], items2: list[list[int]]) -> list[list[int]]:
    items = items1 + items2
    merged = []
    for value, weight in items:
        place = 0
        while place < len(merged) and merged[place][0] != value:
            place += 1
        if place == len(merged):
            merged.append([value, 0])
        merged[place][1] += weight
    return sorted(merged)
