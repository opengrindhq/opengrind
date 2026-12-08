def reverse_str(s: str, k: int) -> str:
    # Wrong on purpose: a last block with fewer than k letters is left alone.
    letters = list(s)
    for start in range(0, len(letters), 2 * k):
        if len(letters) - start < k:
            continue
        left, right = start, start + k - 1
        while left < right:
            letters[left], letters[right] = letters[right], letters[left]
            left += 1
            right -= 1
    return "".join(letters)
