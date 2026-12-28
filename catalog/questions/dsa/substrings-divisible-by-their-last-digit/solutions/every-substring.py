def count_substrings(s: str) -> int:
    digits = [int(c) for c in s]
    total = 0
    for end, d in enumerate(digits):
        remainders = []  # one for every substring that ends here, the shortest first
        if d != 0:
            remainder = 0
            place = 1  # what the digit at start is worth: 1, 10, 100, ... modulo d
            for start in range(end, -1, -1):
                remainder = (remainder + digits[start] * place) % d
                place = place * 10 % d
                remainders.append(remainder)
        starts = remainders.count(0)
        total += starts
    return total
