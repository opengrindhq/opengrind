def maximum_beauty(flowers: list[int], new_flowers: int, target: int, full: int, partial: int) -> int:
    flowers = sorted(flowers)
    n = len(flowers)
    budget = new_flowers
    complete = 0
    i = 0
    while i < n:
        cost = max(0, target - flowers[i])
        if cost > budget:
            break
        budget -= cost
        complete += 1
        i += 1
    if i == n:
        return complete * full
    lowest = min(target - 1, flowers[i] + budget)
    return complete * full + lowest * partial
