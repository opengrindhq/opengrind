def number_of_beautiful_integers(low: int, high: int, k: int) -> int:
    count = 0
    for x in range(low, high + 1):
        if x % k == 0:
            digits = str(x)
            even = sum(1 for ch in digits if ch in "02468")
            odd = len(digits) - even
            if even == odd:
                count += 1
    return count
