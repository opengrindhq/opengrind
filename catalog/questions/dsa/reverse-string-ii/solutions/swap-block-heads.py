def reverse_str(s: str, k: int) -> str:
    letters = list(s)
    for start in range(0, len(letters), 2 * k):
        left = start
        # A block with fewer than k letters left ends at the string's end, so all of them flip.
        right = min(start + k, len(letters)) - 1
        while left < right:
            letters[left], letters[right] = letters[right], letters[left]
            left += 1
            right -= 1
    return "".join(letters)
