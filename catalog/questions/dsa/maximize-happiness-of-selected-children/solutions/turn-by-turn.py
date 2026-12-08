def maximum_happiness_sum(happiness: list[int], k: int) -> int:
    values = list(happiness)
    available = list(range(len(values)))
    total = 0
    for _ in range(k):
        pick = max(available, key=lambda i: values[i])
        total += values[pick]
        available.remove(pick)
        for i in available:
            if values[i] > 0:
                values[i] -= 1
    return total
