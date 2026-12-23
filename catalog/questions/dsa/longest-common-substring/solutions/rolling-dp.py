def longest_common_substring(str1: str, str2: str) -> int:
    n, m = len(str1), len(str2)
    best = 0
    # prev[j]: the length of the shared run ending at letter i - 1 of str1 and letter j of str2.
    prev = [0] * (m + 1)
    for i in range(1, n + 1):
        a = str1[i - 1]
        cur = [0] * (m + 1)
        for j in range(1, m + 1):
            b = str2[j - 1]
            before = prev[j - 1]  # the run ending one letter earlier in both strings
            if a == b:
                run = before + 1
                cur[j] = run
                if run > best:
                    best = run
            # Otherwise cur[j] stays 0: no shared run ends at two different letters.
        prev = cur
    return best
