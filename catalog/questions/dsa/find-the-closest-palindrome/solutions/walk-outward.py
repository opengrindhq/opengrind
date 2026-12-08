def nearest_palindromic(n: str) -> str:
    x = int(n)
    d = 1
    while True:
        for c in (x - d, x + d):
            if c >= 0 and str(c) == str(c)[::-1]:
                return str(c)
        d += 1
