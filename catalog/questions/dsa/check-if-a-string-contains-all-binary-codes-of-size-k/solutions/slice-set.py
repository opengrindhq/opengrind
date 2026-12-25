def has_all_codes(s: str, k: int) -> bool:
    total = 1 << k
    last = len(s) - k  # where the last window starts
    windows = set()
    for i in range(last + 1):
        window = s[i:i + k]
        windows.add(window)
    return len(windows) == total
