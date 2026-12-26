def num_sub(s):
    n = len(s)
    total = 0
    for start in range(n):
        found = 0
        end = start
        while end < n and s[end] == "1":
            found += 1
            end += 1
        total += found
    return total % 1_000_000_007
