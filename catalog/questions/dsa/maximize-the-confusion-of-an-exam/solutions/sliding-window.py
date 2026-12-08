def max_consecutive_answers(answer_key: str, k: int) -> int:
    t = f = 0
    left = 0
    best = 0
    for right, ch in enumerate(answer_key):
        if ch == "T":
            t += 1
        else:
            f += 1
        while min(t, f) > k:
            if answer_key[left] == "T":
                t -= 1
            else:
                f -= 1
            left += 1
        best = max(best, right - left + 1)
    return best
