def lexical_order(n: int) -> list[int]:
    out = []

    def visit(number):
        out.append(number)
        for digit in range(10):
            child = number * 10 + digit
            if child > n:
                break
            visit(child)

    for first in range(1, min(9, n) + 1):
        visit(first)
    return out
