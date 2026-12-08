def count_odd_substrings(s: str, k: int) -> int:
    n = len(s)
    ans = 0
    for i in range(n):
        counts = [0] * 5
        odd = 0
        for j in range(i, n):
            c = ord(s[j]) - 97
            counts[c] += 1
            odd += 1 if counts[c] % 2 else -1
            if odd == k:
                ans += 1
    return ans
