def count_distinct_k_substrings(s: str, k: int) -> int:
    # Wrong on purpose: a set can't say that a second copy of the leaving letter is still inside.
    letters: set[str] = set()
    total = 0
    for right, ch in enumerate(s):
        letters.add(ch)
        if right >= k:
            letters.discard(s[right - k])
        if right >= k - 1 and len(letters) == k:
            total += 1
    return total
