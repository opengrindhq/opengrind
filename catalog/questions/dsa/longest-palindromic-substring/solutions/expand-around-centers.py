def longest_palindrome(s: str) -> str:
    best_start, best_length = 0, 1
    n = len(s)
    for center in range(n):
        for parity in range(2):  # 0: the middle is a letter, 1: the gap after it
            left, right = center, center + parity
            while left >= 0 and right < n and s[left] == s[right]:
                left -= 1
                right += 1
            length = right - left - 1
            if length > best_length:
                best_start, best_length = left + 1, length
    return s[best_start:best_start + best_length]
