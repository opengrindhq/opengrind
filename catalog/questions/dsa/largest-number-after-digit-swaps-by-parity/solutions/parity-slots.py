def largest_integer(num: int) -> int:
    digits = [int(d) for d in str(num)]
    evens = sorted((d for d in digits if d % 2 == 0), reverse=True)
    odds = sorted((d for d in digits if d % 2 == 1), reverse=True)
    result = 0
    for d in digits:
        pick = evens.pop(0) if d % 2 == 0 else odds.pop(0)
        result = result * 10 + pick
    return result
