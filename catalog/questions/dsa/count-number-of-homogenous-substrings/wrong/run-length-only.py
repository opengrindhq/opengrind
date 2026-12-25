def count_homogenous(s: str) -> int:
    # Wrong on purpose: adds each run's length once, so the substrings that start later in the run are missed.
    total = 0
    i = 0
    while i < len(s):
        j = i
        while j < len(s) and s[j] == s[i]:
            j += 1
        total += j - i
        i = j
    return total % 1_000_000_007
