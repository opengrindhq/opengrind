def longest_prefix(s: str) -> str:
    n = len(s)
    for k in range(n - 1, 0, -1):
        # Compare the prefix of length k with the suffix of length k, one letter at a time.
        start = n - k
        same = 0
        while same < k and s[same] == s[start + same]:
            same += 1
        if same == k:
            return s[:k]
    return ""
