def merge_similar_items(items1, items2):
    # Wrong on purpose: a value in both lists takes the second list's weight instead of the total of both.
    items = items1 + items2
    merged = {}
    for value, weight in items:
        merged[value] = weight
    return [[value, merged[value]] for value in sorted(merged)]
