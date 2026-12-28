def count_odd_substrings(s: str, k: int) -> int:
    n = len(s)
    ans = 0
    for start in range(n):
        counts = [0] * 5  # how many times each letter appears in the substring
        odd = 0  # how many of those counts are odd
        for end in range(start, n):
            letter = ord(s[end]) - ord("a")
            counts[letter] += 1
            odd += 1 if counts[letter] % 2 == 1 else -1
            if odd == k:
                ans += 1
    return ans
