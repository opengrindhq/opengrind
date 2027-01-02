def divisibility_array(word, m):
    result = []
    value = 0
    for ch in word:
        digit = ord(ch) - ord("0")
        value = value * 10 + digit
        remainder = value % m
        result.append(1 if remainder == 0 else 0)
    return result
