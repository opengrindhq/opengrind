def shared_property_ids(elements: list[list[int]]) -> list[int]:
    # Wrong on purpose: counts each value over all three properties together, so equal values in different properties match.
    counts = {}
    for row in elements:
        for value in set(row[1:]):
            counts[value] = counts.get(value, 0) + 1
    result = [row[0] for row in elements if any(counts[v] > 1 for v in row[1:])]
    return sorted(result)
