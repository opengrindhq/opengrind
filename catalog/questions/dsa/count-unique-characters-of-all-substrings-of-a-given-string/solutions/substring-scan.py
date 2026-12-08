def unique_letter_string(s: str) -> int:
    n = len(s)
    total = 0
    for i in range(n):
        counts = [0] * 26
        unique = 0
        for j in range(i, n):
            c = ord(s[j]) - 65
            counts[c] += 1
            if counts[c] == 1:
                unique += 1
            elif counts[c] == 2:
                unique -= 1
            total += unique
    return total
