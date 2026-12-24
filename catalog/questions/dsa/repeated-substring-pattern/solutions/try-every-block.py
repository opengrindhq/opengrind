def repeated_substring_pattern(s: str) -> bool:
    n = len(s)
    for k in range(1, n // 2 + 1):
        overlap = n - k  # letters of s that lie over a copy of s moved k places
        same = 0
        spare = n % k
        if spare == 0:
            while same < overlap and s[k + same] == s[same]:
                same += 1
            if same == overlap:
                return True
    return False
