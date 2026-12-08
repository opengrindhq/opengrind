def word_pattern(pattern: str, s: str) -> bool:
    words = s.split(" ")
    if len(words) != len(pattern):
        return False
    m = len(words)
    for i in range(m):
        for j in range(m):
            if (pattern[i] == pattern[j]) != (words[i] == words[j]):
                return False
    return True
