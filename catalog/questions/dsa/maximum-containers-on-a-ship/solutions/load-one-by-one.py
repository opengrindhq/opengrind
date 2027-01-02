def max_containers(n: int, w: int, max_weight: int) -> int:
    loaded = 0
    weight = 0
    for number in range(1, n * n + 1):
        total = weight + w
        if total > max_weight:
            break
        weight = total
        loaded = number
    return loaded
