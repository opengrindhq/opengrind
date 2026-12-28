def count_substrings(s: str, t: str) -> int:
    def has_subsequence(text, pattern):
        matched = 0
        for ch in text:
            if ch == pattern[matched]:
                matched += 1
                if matched == len(pattern):
                    return True
        return False

    n = len(s)
    total = 0
    for start in range(n):
        good = 0
        for end in range(start, n):
            if not has_subsequence(s[start:end + 1], t):
                good += 1
        total += good
    return total
