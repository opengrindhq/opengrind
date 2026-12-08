def largest_palindromic(num: str) -> str:
    counts = [0] * 10
    for ch in num:
        counts[ord(ch) - ord("0")] += 1
    # Each digit 1-9 contributes a mirrored pair for every two copies it has.
    left = "".join(str(d) * (counts[d] // 2) for d in range(9, 0, -1))
    # Zeros can only join the half once a nonzero digit already starts it.
    if left:
        left += "0" * (counts[0] // 2)
    # One leftover digit, the largest with an odd count, can sit alone in the middle.
    middle = next((str(d) for d in range(9, -1, -1) if counts[d] % 2), "")
    if not left:
        return middle or "0"
    return left + middle + left[::-1]
