def string_hash(s: str, k: int) -> str:
    result = []
    for block in range(len(s) // k):
        total = 0
        for i in range(len(s)):
            if i // k == block:
                value = ord(s[i]) - ord("a")
                total += value
        rest = total % 26
        letter = chr(ord("a") + rest)
        result.append(letter)
    return "".join(result)
