def max_circular_sum(arr: list[int]) -> int:
    values = sorted(arr)
    n = len(values)
    order = []
    lo, hi = 0, n - 1
    for i in range(n):
        if i % 2 == 0:
            order.append(values[lo])
            lo += 1
        else:
            order.append(values[hi])
            hi -= 1
    total = 0
    for i in range(n):
        j = (i + 1) % n  # the next spot, back to 0 after the last
        gap = abs(order[i] - order[j])
        total += gap
    return total
