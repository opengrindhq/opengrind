def count_at_least(n: int, ranges: list[list[int]], queries: list[int]) -> list[int]:
    m = len(ranges)
    marks = [0] * (n + 1)
    for left, right in ranges:
        past = right + 1
        marks[left] += 1
        marks[past] -= 1
    freq = [0] * (m + 2)
    coins = 0
    for i in range(n):
        coins += marks[i]
        freq[coins] += 1
    at_least = [0] * (m + 2)
    for top in range(m, -1, -1):
        more = at_least[top + 1]
        at_least[top] = freq[top] + more
    out = []
    for x in queries:
        count = at_least[x] if x <= m else 0
        out.append(count)
    return out
