def monotone_increasing_digits(n: int) -> int:
    digits = list(str(n))
    i = 1
    while i < len(digits) and digits[i - 1] <= digits[i]:
        i += 1
    if i < len(digits):
        # Lower the digit before the first drop, stepping back over earlier digits that now drop too.
        while i > 0 and digits[i - 1] > digits[i]:
            digits[i - 1] = str(int(digits[i - 1]) - 1)
            i -= 1
        for j in range(i + 1, len(digits)):
            digits[j] = "9"
    answer = int("".join(digits))
    return answer
