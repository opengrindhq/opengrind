def sum_scores(s: str) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        score = 0
        while start + score < n and s[score] == s[start + score]:
            score += 1
        total += score
    return total
