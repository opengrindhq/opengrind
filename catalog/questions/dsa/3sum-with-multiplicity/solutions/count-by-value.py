def three_sum_multi(arr: list[int], target: int) -> int:
    copies = [0] * 101
    for x in arr:
        copies[x] += 1
    total = 0
    for a in range(101):
        for b in range(a, 101):
            c = target - a - b
            if c < b or c > 100:
                continue
            if a == b == c:
                ways = copies[a] * (copies[a] - 1) * (copies[a] - 2) // 6
            elif a == b:
                ways = copies[a] * (copies[a] - 1) // 2 * copies[c]
            elif b == c:
                ways = copies[a] * (copies[b] * (copies[b] - 1) // 2)
            else:
                ways = copies[a] * copies[b] * copies[c]
            total += ways
    return total % (10**9 + 7)
