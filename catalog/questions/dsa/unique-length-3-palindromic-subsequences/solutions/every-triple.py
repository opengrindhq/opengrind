def count_palindromic_subsequence(s: str) -> int:
    found = set()
    n = len(s)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if s[i] == s[k]:
                    found.add(s[i] + s[j] + s[k])
    return len(found)
