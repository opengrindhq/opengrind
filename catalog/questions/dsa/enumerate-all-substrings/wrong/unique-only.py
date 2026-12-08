def all_substrings(s):
    seen = set()
    for start in range(len(s)):
        for end in range(start + 1, len(s) + 1):
            seen.add(s[start:end])
    return list(seen)
