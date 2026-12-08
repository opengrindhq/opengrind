def count_homogenous(s: str) -> int:
    total = 0
    for i in range(len(s)):
        j = i
        while j < len(s) and s[j] == s[i]:
            total += 1
            j += 1
    return total % 1_000_000_007
