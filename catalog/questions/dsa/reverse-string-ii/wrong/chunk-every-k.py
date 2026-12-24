def reverse_str(s: str, k: int) -> str:
    # Wrong on purpose: reverses every chunk of k letters, not only every other one.
    letters = list(s)
    n = len(letters)
    for start in range(0, n, k):
        end = min(start + k, n)
        left, right = start, end - 1
        while left < right:
            letters[left], letters[right] = letters[right], letters[left]
            left += 1
            right -= 1
    return "".join(letters)
