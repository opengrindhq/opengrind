def all_substrings(s):
    result = []
    for start in range(len(s)):
        for end in range(start + 1, len(s) + 1):
            result.append(s[start:end])
    return result
