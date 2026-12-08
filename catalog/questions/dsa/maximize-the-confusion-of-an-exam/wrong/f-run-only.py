def max_consecutive_answers(answer_key: str, k: int) -> int:
    # Wrong on purpose: only ever turns F into T, so a run of F's is never considered.
    left = 0
    f = 0
    best = 0
    for right, ch in enumerate(answer_key):
        if ch == "F":
            f += 1
        while f > k:
            if answer_key[left] == "F":
                f -= 1
            left += 1
        best = max(best, right - left + 1)
    return best
