def largest_palindromic(num: str) -> str:
    counts = [0] * 10
    for ch in num:
        digit = ord(ch) - ord("0")
        counts[digit] += 1
    # A pair puts one copy on each side, so the left half gets half of the copies, larger digits first.
    left = "".join(str(d) * (counts[d] // 2) for d in range(9, 0, -1))
    # Pairs of zeros go in only when another digit already stands in front of them.
    zero_pairs = counts[0] // 2
    if left:
        left += "0" * zero_pairs
    # The middle takes one spare copy: the largest digit with an odd count.
    middle = next((str(d) for d in range(9, -1, -1) if counts[d] % 2), "")
    if not left:
        return middle or "0"
    right = left[::-1]
    return left + middle + right
