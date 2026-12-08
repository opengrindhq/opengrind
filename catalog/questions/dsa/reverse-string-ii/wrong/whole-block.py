def reverse_str(s: str, k: int) -> str:
    # Wrong on purpose: reverses each whole block of 2k letters.
    letters = list(s)
    for start in range(0, len(letters), 2 * k):
        left, right = start, min(start + 2 * k, len(letters)) - 1
        while left < right:
            letters[left], letters[right] = letters[right], letters[left]
            left += 1
            right -= 1
    return "".join(letters)
