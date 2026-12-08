def count_at_least(n: int, ranges: list[list[int]], queries: list[int]) -> list[int]:
    # Wrong on purpose: counts boxes with exactly x coins instead of at least x.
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
    return [freq[x] if x <= m else 0 for x in queries]
