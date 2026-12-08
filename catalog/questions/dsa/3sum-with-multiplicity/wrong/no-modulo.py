def three_sum_multi(arr: list[int], target: int) -> int:
    # Wrong on purpose: the exact count is right, but the modulo is never applied.
    count = [0] * 101
    for x in arr:
        count[x] += 1
    total = 0
    for a in range(101):
        for b in range(a, 101):
            c = target - a - b
            if c < b or c > 100:
                continue
            if a == b == c:
                total += count[a] * (count[a] - 1) * (count[a] - 2) // 6
            elif a == b:
                total += count[a] * (count[a] - 1) // 2 * count[c]
            elif b == c:
                total += count[a] * (count[b] * (count[b] - 1) // 2)
            else:
                total += count[a] * count[b] * count[c]
    return total
