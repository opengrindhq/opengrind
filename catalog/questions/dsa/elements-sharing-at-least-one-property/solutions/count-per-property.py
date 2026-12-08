def shared_property_ids(elements: list[list[int]]) -> list[int]:
    counts = [{}, {}, {}]
    for row in elements:
        for p in range(3):
            value = row[p + 1]
            counts[p][value] = counts[p].get(value, 0) + 1
    result = [row[0] for row in elements if any(counts[p][row[p + 1]] > 1 for p in range(3))]
    return sorted(result)
