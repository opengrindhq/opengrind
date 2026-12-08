def sub_str_hash(s, power, modulo, k, hash_value):
    # Wrong on purpose: builds each window's hash left to right, so the first letter gets the largest weight.
    for start in range(len(s) - k + 1):
        h = 0
        for ch in s[start:start + k]:
            h = (h * power + (ord(ch) - 96)) % modulo
        if h == hash_value:
            return s[start:start + k]
    return ""
