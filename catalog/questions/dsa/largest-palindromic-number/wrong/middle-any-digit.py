def largest_palindromic(num: str) -> str:
    # Wrong on purpose: the middle digit is taken as the largest digit present, even if its count is even.
    counts = [0] * 10
    for ch in num:
        counts[ord(ch) - ord("0")] += 1
    left = "".join(str(d) * (counts[d] // 2) for d in range(9, 0, -1))
    if left:
        left += "0" * (counts[0] // 2)
    middle = next((str(d) for d in range(9, -1, -1) if counts[d]), "")
    if not left:
        return middle or "0"
    return left + middle + left[::-1]
