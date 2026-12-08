def num_sub(s):
    total = 0
    for start in range(len(s)):
        end = start
        while end < len(s) and s[end] == "1":
            total += 1
            end += 1
    return total % 1_000_000_007
