def rotate_string(text: str, d: int) -> list[str]:
    n = len(text)
    k = d % n
    left = text[k:] + text[:k]
    # A right rotation by k is a left rotation by n - k.
    right = text[n - k:] + text[:n - k]
    return [left, right]
