def has_all_codes(s: str, k: int) -> bool:
    windows = set()
    for i in range(len(s) - k + 1):
        windows.add(s[i:i + k])
    return len(windows) == 1 << k
