def mastermind_score(original: str, guess: str) -> int:
    # Wrong on purpose: a free colour is never used up when it scores.
    score = 0
    free = []
    for a, b in zip(original, guess):
        if a == b:
            score += 2
        else:
            free.append(a)
    for a, b in zip(original, guess):
        if a != b and b in free:
            score += 1
    return score
