def check_zero_ones(s: str) -> bool:
    longest = [0, 0]
    for start in range(len(s)):
        end = start
        while end < len(s) and s[end] == s[start]:
            end += 1
        length = end - start
        k = int(s[start])
        longest[k] = max(longest[k], length)
    return longest[1] > longest[0]
