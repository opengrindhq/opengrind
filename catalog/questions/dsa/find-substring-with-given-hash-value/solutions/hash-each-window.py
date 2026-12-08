def sub_str_hash(s, power, modulo, k, hash_value):
    for start in range(len(s) - k + 1):
        h, weight = 0, 1
        for ch in s[start:start + k]:
            h = (h + (ord(ch) - 96) * weight) % modulo
            weight = weight * power % modulo
        if h == hash_value:
            return s[start:start + k]
    return ""
