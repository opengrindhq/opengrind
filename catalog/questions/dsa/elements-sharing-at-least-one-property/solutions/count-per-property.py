def shared_property_ids(elements: list[list[int]]) -> list[int]:
    counts = [{}, {}, {}]
    for row in elements:
        for p in range(3):
            value = row[p + 1]
            counts[p][value] = counts[p].get(value, 0) + 1
    result = []
    for row in elements:
        for p in range(3):
            count = counts[p][row[p + 1]]
            if count > 1:
                result.append(row[0])
                break
    return sorted(result)
