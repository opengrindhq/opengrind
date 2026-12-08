def num_of_strings(patterns: list[str], word: str) -> int:
    count = 0
    for p in patterns:
        m = len(p)
        for start in range(len(word) - m + 1):
            if word[start:start + m] == p:
                count += 1
                break
    return count
