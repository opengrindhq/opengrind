def gcd_of_strings(str1: str, str2: str) -> str:
    for k in range(min(len(str1), len(str2)), 0, -1):
        piece = str1[:k]
        over1, over2 = len(str1) % k, len(str2) % k
        if over1 == 0 and over2 == 0:
            if piece * (len(str1) // k) == str1 and piece * (len(str2) // k) == str2:
                return piece
    return ""
