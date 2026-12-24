def monotone_increasing_digits(n: int) -> int:
    x = n
    while True:
        digits = str(x)
        drop = 1  # walks to the first digit smaller than the one before it, or past the end
        while drop < len(digits) and digits[drop - 1] <= digits[drop]:
            drop += 1
        if drop == len(digits):
            return x
        x -= 1
