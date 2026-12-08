def largest_palindromic(num: str) -> str:
    # Wrong on purpose: zero pairs go into the half even when no other digit is there.
    counts = [0] * 10
    for ch in num:
        counts[ord(ch) - ord("0")] += 1
    half = "".join(str(d) * (counts[d] // 2) for d in range(9, -1, -1))
    middle = next((str(d) for d in range(9, -1, -1) if counts[d] % 2), "")
    if not half and not middle:
        return "0"
    return half + middle + half[::-1]
