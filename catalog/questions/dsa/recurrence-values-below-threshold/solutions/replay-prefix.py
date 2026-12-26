def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    out = []
    for i in range(len(a)):
        running = 0  # start over for every position
        for j in range(i + 1):
            x = a[j]
            total = x * running + b
            running = total % m
        if running <= k:
            out.append(running)
    return out
