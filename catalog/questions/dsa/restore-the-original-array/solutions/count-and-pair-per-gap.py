def recover_array(nums: list[int]) -> list[int]:
    values = sorted(nums)
    lowest = values[0]
    for high in sorted(set(values)):
        gap = high - lowest
        if gap <= 0 or gap % 2:
            continue
        k = gap // 2
        counts = {}
        for v in values:
            counts[v] = counts.get(v, 0) + 1
        arr = []
        for v in sorted(counts):
            c = counts[v]
            if c == 0:
                continue
            if counts.get(v + 2 * k, 0) < c:
                break
            counts[v + 2 * k] -= c
            counts[v] = 0
            arr.extend([v + k] * c)
        else:
            return arr
    return []
