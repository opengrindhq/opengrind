def largest_palindromic(num: str) -> str:
    # Wrong on purpose: pairs of zeros go into the left half even when no other digit stands in front of them.
    counts = [0] * 10
    for ch in num:
        digit = ord(ch) - ord("0")
        counts[digit] += 1
    left = "".join(str(d) * (counts[d] // 2) for d in range(9, -1, -1))
    middle = next((str(d) for d in range(9, -1, -1) if counts[d] % 2), "")
    if not left and not middle:
        return "0"
    right = left[::-1]
    return left + middle + right
