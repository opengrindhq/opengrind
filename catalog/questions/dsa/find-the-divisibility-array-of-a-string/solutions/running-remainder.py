def divisibility_array(word, m):
    result = []
    remainder = 0
    for ch in word:
        digit = ord(ch) - ord("0")
        tens = remainder * 10
        total = tens + digit
        remainder = total % m
        result.append(1 if remainder == 0 else 0)
    return result
