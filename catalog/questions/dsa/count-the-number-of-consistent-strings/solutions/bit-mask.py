def count_consistent_strings(allowed, words):
    allowed_bits = 0
    for allowed_letter in allowed:
        allowed_bits |= 1 << (ord(allowed_letter) - ord("a"))
    count = 0
    for word in words:
        word_bits = 0
        for letter in word:
            word_bits |= 1 << (ord(letter) - ord("a"))
        outside = word_bits & ~allowed_bits
        if outside == 0:
            count += 1
    return count
