def count_consistent_strings(allowed, words):
    allowed_bits = 0
    for ch in allowed:
        allowed_bits |= 1 << (ord(ch) - ord("a"))
    count = 0
    for word in words:
        bits = 0
        for ch in word:
            bits |= 1 << (ord(ch) - ord("a"))
        if (bits & ~allowed_bits) == 0:
            count += 1
    return count
