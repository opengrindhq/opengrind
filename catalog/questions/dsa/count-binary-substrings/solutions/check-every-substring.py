def count_binary_substrings(s: str) -> int:
    n = len(s)
    total = 0
    for i in range(n):
        for j in range(i + 2, n + 1, 2):
            half = (j - i) // 2
            sub = s[i:j]
            if sub == "0" * half + "1" * half or sub == "1" * half + "0" * half:
                total += 1
    return total
