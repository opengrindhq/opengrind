def all_substrings(s):
    seen = set()
    for start in range(len(s)):
        for end in range(start + 1, len(s) + 1):
            substring = s[start:end]
            seen.add(substring)
    return list(seen)
