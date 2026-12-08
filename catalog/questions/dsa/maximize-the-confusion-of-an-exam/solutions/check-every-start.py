def max_consecutive_answers(answer_key: str, k: int) -> int:
    n = len(answer_key)
    best = 0
    for i in range(n):
        t = f = 0
        for j in range(i, n):
            if answer_key[j] == "T":
                t += 1
            else:
                f += 1
            if min(t, f) > k:
                break
            best = max(best, j - i + 1)
    return best
