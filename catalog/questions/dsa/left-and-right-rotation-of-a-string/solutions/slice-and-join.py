def rotate_string(text: str, d: int) -> list[str]:
    n = len(text)
    # A full turn of n moves changes nothing, so only the moves left over count.
    k = d % n
    left = text[k:] + text[:k]
    # The last k letters start at n - k, so the right rotation cuts there.
    right = text[n - k:] + text[:n - k]
    return [left, right]
