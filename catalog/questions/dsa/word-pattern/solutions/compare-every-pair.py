def word_pattern(pattern: str, s: str) -> bool:
    words = s.split(" ")
    if len(words) != len(pattern):
        return False
    m = len(words)
    for i in range(m):
        for j in range(m):
            same_letter = pattern[i] == pattern[j]
            same_word = words[i] == words[j]
            if same_letter != same_word:
                return False
    return True
