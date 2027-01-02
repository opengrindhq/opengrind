def sub_str_hash(s: str, power: int, modulo: int, k: int, hash_value: int) -> str:
    def value(i):
        return ord(s[i]) - ord("a") + 1

    start = len(s) - k
    # Hash the last window in full, from its last letter back to its first.
    h = 0
    for t in range(k - 1, -1, -1):
        h = (h * power + value(start + t)) % modulo
    # Weight of a window's last letter, the one that leaves when the window moves left.
    top = pow(power, k - 1, modulo)
    found = -1
    for i in range(start, -1, -1):
        if i < start:
            leaving = i + k
            lost, gained = value(leaving), value(i)
            share = lost * top % modulo
            kept = (h - share) % modulo
            rolled = kept * power + gained
            h = rolled % modulo
        if h == hash_value:
            found = i  # a later match starts further left, so it replaces this one
    return s[found:found + k] if found >= 0 else ""
