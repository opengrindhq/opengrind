def string_hash(s: str, k: int) -> str:
    result = []
    for start in range(0, len(s), k):
        total = 0
        for i in range(start, start + k):
            value = ord(s[i]) - ord("a")
            total += value
        rest = total % 26
        letter = chr(ord("a") + rest)
        result.append(letter)
    return "".join(result)
