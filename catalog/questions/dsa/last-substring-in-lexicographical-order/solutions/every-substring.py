def last_substring(s: str) -> str:
    return max(s[i:j] for i in range(len(s)) for j in range(i + 1, len(s) + 1))
