def all_substrings(s):
    result = []
    for start in range(len(s)):
        for end in range(start + 1, len(s) + 1):  # end is the position just after the last letter
            substring = s[start:end]
            result.append(substring)
    return result
