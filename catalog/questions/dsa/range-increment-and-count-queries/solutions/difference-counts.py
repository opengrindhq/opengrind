def count_at_least(n: int, ranges: list[list[int]], queries: list[int]) -> list[int]:
    m = len(ranges)
    marks = [0] * (n + 1)
    for left, right in ranges:
        marks[left] += 1
        marks[right + 1] -= 1
    freq = [0] * (m + 2)
    coins = 0
    for i in range(n):
        coins += marks[i]
        freq[coins] += 1
    at_least = [0] * (m + 2)
    for x in range(m, -1, -1):
        at_least[x] = at_least[x + 1] + freq[x]
    return [at_least[x] if x <= m else 0 for x in queries]
