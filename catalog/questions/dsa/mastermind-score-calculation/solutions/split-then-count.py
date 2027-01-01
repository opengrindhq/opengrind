def mastermind_score(original: str, guess: str) -> int:
    n = len(original)
    score = 0
    left = {"R": 0, "Y": 0, "G": 0, "B": 0}  # free colours in the original
    for i in range(n):
        if original[i] == guess[i]:
            score += 2
        else:
            left[original[i]] += 1
    for j in range(n):
        if original[j] == guess[j]:
            continue
        want = guess[j]
        free = left[want]
        if free > 0:
            score += 1
            left[want] -= 1
    return score
