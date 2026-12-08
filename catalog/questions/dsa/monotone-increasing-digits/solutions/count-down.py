def monotone_increasing_digits(n: int) -> int:
    x = n
    while True:
        s = str(x)
        if all(s[i - 1] <= s[i] for i in range(1, len(s))):
            return x
        x -= 1
