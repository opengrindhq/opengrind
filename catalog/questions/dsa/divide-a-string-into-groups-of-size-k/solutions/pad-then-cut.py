def divide_string(s: str, k: int, fill: str) -> list[str]:
    pad = (-len(s)) % k
    s = s + fill * pad
    return [s[i:i + k] for i in range(0, len(s), k)]
