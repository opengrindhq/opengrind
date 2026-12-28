def selling_wood(m: int, n: int, prices: list[list[int]]) -> int:
    price = {(tall, wide): amount for tall, wide, amount in prices}

    def best_of(h: int, w: int) -> int:
        value = price.get((h, w), 0)  # sold whole, or worth nothing if nobody prices this shape
        # Cut across: a top piece i tall and a bottom piece h - i tall.
        for i in range(1, h):
            first = best_of(i, w)
            second = best_of(h - i, w)
            total = first + second
            value = max(value, total)
        # Cut down: a left piece j wide and a right piece w - j wide.
        for j in range(1, w):
            first = best_of(h, j)
            second = best_of(h, w - j)
            total = first + second
            value = max(value, total)
        return value

    return best_of(m, n)
