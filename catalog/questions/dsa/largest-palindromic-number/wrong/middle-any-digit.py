def largest_palindromic(num: str) -> str:
    # Wrong on purpose: the middle takes the largest digit present, even when its count is even and it has no spare copy.
    counts = [0] * 10
    for ch in num:
        digit = ord(ch) - ord("0")
        counts[digit] += 1
    left = "".join(str(d) * (counts[d] // 2) for d in range(9, 0, -1))
    zero_pairs = counts[0] // 2
    if left:
        left += "0" * zero_pairs
    middle = next((str(d) for d in range(9, -1, -1) if counts[d]), "")
    if not left:
        return middle or "0"
    right = left[::-1]
    return left + middle + right
