def nth_without_nine(n: int) -> int:
    result = 0
    place = 1
    while n > 0:
        n, digit = divmod(n, 9)
        result += digit * place
        place *= 10
    return result
