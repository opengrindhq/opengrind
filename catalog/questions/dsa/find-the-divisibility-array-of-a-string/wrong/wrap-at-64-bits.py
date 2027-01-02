def divisibility_array(word, m):
    # Wrong on purpose: keeps the whole prefix in a 64-bit integer, so bits above the low 64 are lost.
    result = []
    value = 0
    for ch in word:
        value = (value * 10 + ord(ch) - ord("0")) & 0xFFFFFFFFFFFFFFFF
        result.append(1 if value % m == 0 else 0)
    return result
