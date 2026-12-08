def check_partitioning(s: str) -> bool:
    n = len(s)
    prefix_ok = [s[:i + 1] == s[:i + 1][::-1] for i in range(n)]
    suffix_ok = [s[i:] == s[i:][::-1] for i in range(n)]
    for center in range(n):
        for left, right in ((center, center), (center, center + 1)):
            while left >= 0 and right < n and s[left] == s[right]:
                if left >= 1 and prefix_ok[left - 1] and right + 1 < n and suffix_ok[right + 1]:
                    return True
                left -= 1
                right += 1
    return False
