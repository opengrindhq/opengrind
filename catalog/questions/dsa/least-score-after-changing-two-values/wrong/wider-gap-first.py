def least_score(values: list[int]) -> int:
    # Wrong on purpose: twice, drop whichever end has the wider gap to its neighbour, looking one step ahead only.
    ordered = sorted(values)
    low, high = 0, len(ordered) - 1
    for _ in range(2):
        if ordered[low + 1] - ordered[low] >= ordered[high] - ordered[high - 1]:
            low += 1
        else:
            high -= 1
    return ordered[high] - ordered[low]
