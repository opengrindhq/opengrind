def string_hash(s: str, k: int) -> str:
    result = []
    for start in range(0, len(s), k):
        total = 0
        for ch in s[start:start + k]:
            total += ord(ch) - ord("a")
        result.append(chr(ord("a") + total % 26))
    return "".join(result)
