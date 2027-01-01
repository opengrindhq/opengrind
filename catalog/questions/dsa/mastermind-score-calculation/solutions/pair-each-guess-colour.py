def mastermind_score(original: str, guess: str) -> int:
    n = len(original)
    score = 0
    used = [False] * n  # original positions that already gave 1 point
    for i in range(n):
        point = 0
        partner = -1  # the original position that guess[i] pairs with
        if original[i] == guess[i]:
            point = 2
        else:
            for j in range(n):
                if not used[j] and original[j] != guess[j] and original[j] == guess[i]:
                    partner = j
                    used[j] = True
                    point = 1
                    break
        score += point
    return score
