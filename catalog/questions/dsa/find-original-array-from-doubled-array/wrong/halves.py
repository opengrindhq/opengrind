def find_original_array(changed: list[int]) -> list[int]:
    # Wrong on purpose: sorts the list and pairs the first half with the second half, position by position.
    s = sorted(changed)
    n = len(s)
    if n % 2:
        return []
    h = n // 2
    for i in range(h):
        if s[i] * 2 != s[i + h]:
            return []
    return s[:h]
