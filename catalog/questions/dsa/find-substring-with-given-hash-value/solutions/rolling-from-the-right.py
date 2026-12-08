def sub_str_hash(s: str, power: int, modulo: int, k: int, hash_value: int) -> str:
    n = len(s)
    vals = [ord(c) - ord("a") + 1 for c in s]
    # Weight of the last letter of a window: it is the one that leaves when the window slides left.
    top = pow(power, k - 1, modulo)
    start = n - k
    # Hash of the last window, built from its last letter back to its first.
    h = 0
    for t in range(k - 1, -1, -1):
        h = (h * power + vals[start + t]) % modulo
    answer = ""
    for i in range(start, -1, -1):
        if h == hash_value:
            answer = s[i:i + k]  # later checks overwrite this, so the earliest match wins
        if i > 0:
            h = (vals[i - 1] + power * (h - vals[i + k - 1] * top)) % modulo
    return answer
