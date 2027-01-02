def sub_str_hash(s: str, power: int, modulo: int, k: int, hash_value: int) -> str:
    for start in range(len(s) - k + 1):
        h, weight = 0, 1
        for t in range(k):
            if t > 0:
                weight = weight * power % modulo  # each letter weighs power times the one before it
            at = start + t
            value = ord(s[at]) - ord("a") + 1
            share = value * weight % modulo
            h = (h + share) % modulo
        if h == hash_value:
            return s[start:start + k]
    return ""
