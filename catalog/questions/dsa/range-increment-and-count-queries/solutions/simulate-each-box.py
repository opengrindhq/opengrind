def count_at_least(n: int, ranges: list[list[int]], queries: list[int]) -> list[int]:
    coins = [0] * n
    for left, right in ranges:
        for i in range(left, right + 1):
            coins[i] += 1
    return [sum(1 for c in coins if c >= x) for x in queries]
