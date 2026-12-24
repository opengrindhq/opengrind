def is_happy(n):
    seen = set()
    while n != 1 and n not in seen:
        seen.add(n)
        value = n
        squares = [int(d) ** 2 for d in str(value)]
        n = sum(squares)
    return n == 1
