def max_consecutive_answers(answer_key: str, k: int) -> int:
    n = len(answer_key)
    best = 0
    for start in range(n):
        t = f = 0
        for end in range(start, n):
            if answer_key[end] == "T":
                t += 1
            else:
                f += 1
            changes = min(t, f)  # turn the letter there is less of into the other
            if changes > k:
                break
            length = end - start + 1
            best = max(best, length)
    return best
