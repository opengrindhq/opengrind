def make_sub_k_sum_equal(arr: list[int], k: int) -> int:
    n = len(arr)
    placed = [False] * n
    total = 0
    for start in range(n):
        if placed[start]:
            continue
        # Jump k places at a time from start. Every position reached must end up holding one value.
        positions = []
        i = start
        while not placed[i]:
            placed[i] = True
            positions.append(i)
            i = (i + k) % n
        values = [arr[p] for p in positions]
        # Some value already in the group is a cheapest target, so price each one.
        best = -1
        for target in values:
            gaps = [abs(v - target) for v in values]
            cost = sum(gaps)
            if best == -1 or cost < best:
                best = cost
        total += best
    return total
