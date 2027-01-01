def maximum_score(a: int, b: int, c: int) -> int:
    total = 0
    biggest = 0
    for pile in (a, b, c):
        total += pile
        biggest = max(biggest, pile)
    half = total // 2  # every turn uses two stones
    rest = total - biggest  # every turn uses at least one stone from outside the biggest pile
    score = min(half, rest)
    return score
