def has_all_codes(s: str, k: int) -> bool:
    # Wrong on purpose: the window that ends the string is never looked at.
    windows = set()
    for i in range(len(s) - k):
        windows.add(s[i:i + k])
    return len(windows) == 1 << k
