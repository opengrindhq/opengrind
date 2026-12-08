def get_smallest_string(n: int, k: int) -> str:
    # Every letter is at least 'a', worth 1, so only the points beyond that are free to place.
    letters = [1] * n
    spare = k - n
    for i in range(n - 1, -1, -1):
        add = min(25, spare)
        letters[i] += add
        spare -= add
    return "".join(chr(ord("a") + value - 1) for value in letters)
