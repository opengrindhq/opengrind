def divide_string(s: str, k: int, fill: str) -> list[str]:
    # Wrong on purpose: always adds k minus the remainder, so an exact fit gets an extra all-fill group.
    pad = k - len(s) % k
    s = s + fill * pad
    return [s[i:i + k] for i in range(0, len(s), k)]
