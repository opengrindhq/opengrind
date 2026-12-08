def mastermind_score(original: str, guess: str) -> int:
    score = 0
    left = {}
    for a, b in zip(original, guess):
        if a == b:
            score += 2
        else:
            left[a] = left.get(a, 0) + 1
    for a, b in zip(original, guess):
        if a != b and left.get(b, 0) > 0:
            score += 1
            left[b] -= 1
    return score
