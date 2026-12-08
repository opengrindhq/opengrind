def min_time_to_restore(word: str, k: int) -> int:
    # Wrong on purpose: the word must come back as a rotation of itself, as if the removed letters returned in order.
    n = len(word)
    t = 1
    while t * k < n:
        shift = t * k
        if word[shift:] + word[:shift] == word:
            return t
        t += 1
    return (n + k - 1) // k
