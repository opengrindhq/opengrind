def is_k_palindrome(s: str, k: int) -> bool:
    n = len(s)
    next_row = [0] * n
    for i in range(n - 1, -1, -1):
        cur = [0] * n
        cur[i] = 1
        for j in range(i + 1, n):
            if s[i] == s[j]:
                cur[j] = next_row[j - 1] + 2
            else:
                cur[j] = max(next_row[j], cur[j - 1])
        next_row = cur
    return n - next_row[n - 1] <= k
