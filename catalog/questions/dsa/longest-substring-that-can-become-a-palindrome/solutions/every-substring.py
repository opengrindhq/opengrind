def longest_palindrome_length(s: str) -> int:
    best = 0
    n = len(s)
    for start in range(n):
        parity = [0] * 10  # 1 for each digit whose count in the substring is odd
        odd = 0  # how many digits have an odd count
        for end in range(start, n):
            d = int(s[end])
            parity[d] ^= 1
            odd += 1 if parity[d] else -1
            length = end - start + 1
            if odd <= 1:
                best = max(best, length)
    return best
