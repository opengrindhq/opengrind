def beautiful_array(n: int) -> list[int]:
    arr = [1]
    while len(arr) < n:
        # Odd copies first, then even copies: a block of one parity never has a middle value from the other.
        arr = [2 * x - 1 for x in arr if 2 * x - 1 <= n] + [2 * x for x in arr if 2 * x <= n]
    return arr
