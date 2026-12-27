def count_at_least(n: int, ranges: list[list[int]], queries: list[int]) -> list[int]:
    coins = [0] * n
    for left, right in ranges:
        for box in range(left, right + 1):
            coins[box] += 1
    out = []
    for x in queries:
        count = 0
        for held in coins:
            if held >= x:
                count += 1
        out.append(count)
    return out
