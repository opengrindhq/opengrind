def max_consecutive_answers(answer_key: str, k: int) -> int:
    # Wrong on purpose: when the window breaks, it restarts at the current answer instead of sliding.
    t = f = 0
    start = 0
    best = 0
    for i, ch in enumerate(answer_key):
        if ch == "T":
            t += 1
        else:
            f += 1
        if min(t, f) > k:
            start = i
            t, f = (1, 0) if ch == "T" else (0, 1)
        best = max(best, i - start + 1)
    return best
