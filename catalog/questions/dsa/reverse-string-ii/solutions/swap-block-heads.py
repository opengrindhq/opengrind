def reverse_str(s: str, k: int) -> str:
    letters = list(s)
    n = len(letters)
    for start in range(0, n, 2 * k):
        # The flipped stretch stops after k letters, or at the string's end if that comes first.
        end = min(start + k, n)
        left, right = start, end - 1
        while left < right:
            first, last = letters[left], letters[right]
            letters[left], letters[right] = last, first
            left += 1
            right -= 1
    return "".join(letters)
