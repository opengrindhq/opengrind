def beautiful_array(n: int) -> list[int]:
    # Wrong on purpose: every odd number in order, then every even number in order, with no split inside the odd block.
    arr = []
    for first in (1, 2):
        block = list(range(first, n + 1, 2))
        arr = arr + block
    return arr
