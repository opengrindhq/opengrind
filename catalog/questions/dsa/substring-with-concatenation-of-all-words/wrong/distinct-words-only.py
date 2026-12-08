def find_substring(s: str, words: list[str]) -> list[int]:
    # Wrong on purpose: checks that each piece is some word, ignoring how many times each word is needed.
    k = len(words[0])
    m = len(words)
    allowed = set(words)
    result = []
    for start in range(len(s) - k * m + 1):
        if all(s[start + j * k : start + (j + 1) * k] in allowed for j in range(m)):
            result.append(start)
    return result
