def find_strobogrammatic(n: int) -> list[str]:
    if n == 1:
        return ["0", "1", "8"]
    outer = [("1", "1"), ("6", "9"), ("8", "8"), ("9", "6")]
    inner = outer + [("0", "0")]
    # Each pair fills one place from the left and its turned digit from the right.
    halves = [("", "")]
    for depth in range(n // 2):
        options = outer if depth == 0 else inner
        grown = []
        for left, right in halves:
            for a, b in options:
                grown.append((left + a, right + b))
        halves = grown
    middles = ["0", "1", "8"] if n % 2 else [""]
    result = []
    for left, right in halves:
        # right was filled from the end of the number, so it is read backwards here.
        result += [left + middle + right[::-1] for middle in middles]
    return result
