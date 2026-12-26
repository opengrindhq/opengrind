def num_of_strings(patterns: list[str], word: str) -> int:
    count = 0
    for p in patterns:
        m = len(p)
        last = len(word) - m  # the last start where p fits
        for start in range(last + 1):
            window = word[start:start + m]
            if window == p:
                count += 1
                break
    return count
