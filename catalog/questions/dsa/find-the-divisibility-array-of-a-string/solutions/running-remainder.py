def divisibility_array(word, m):
    result = []
    remainder = 0
    for ch in word:
        remainder = (remainder * 10 + ord(ch) - ord("0")) % m
        result.append(1 if remainder == 0 else 0)
    return result
