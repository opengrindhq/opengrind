def three_sum_multi(arr: list[int], target: int) -> int:
    # Wrong on purpose: multiplies the counts even when two or three of the values are the same.
    count = [0] * 101
    for x in arr:
        count[x] += 1
    total = 0
    for a in range(101):
        for b in range(a, 101):
            c = target - a - b
            if b <= c <= 100:
                total += count[a] * count[b] * count[c]
    return total % (10**9 + 7)
