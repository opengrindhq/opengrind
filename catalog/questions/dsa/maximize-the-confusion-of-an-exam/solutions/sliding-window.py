def max_consecutive_answers(answer_key: str, k: int) -> int:
    t = f = 0
    left = 0
    best = 0
    for right, ch in enumerate(answer_key):
        if ch == "T":
            t += 1
        else:
            f += 1
        changes = min(t, f)  # turn the letter there is less of into the other
        while changes > k:
            if answer_key[left] == "T":
                t -= 1
            else:
                f -= 1
            left += 1
            changes = min(t, f)
        length = right - left + 1
        best = max(best, length)
    return best
