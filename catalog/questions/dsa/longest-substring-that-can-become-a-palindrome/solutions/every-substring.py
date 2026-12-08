def longest_palindrome_length(s: str) -> int:
    best = 0
    for start in range(len(s)):
        parity = [0] * 10
        odd = 0
        for end in range(start, len(s)):
            d = int(s[end])
            parity[d] ^= 1
            odd += 1 if parity[d] else -1
            if odd <= 1:
                best = max(best, end - start + 1)
    return best
