LIMIT = 2**31


def split_into_fibonacci(num: str) -> list[int]:
    n = len(num)
    # Every way to place cuts in the n - 1 gaps between the digits, checked one at a time.
    for cuts in range(1 << (n - 1)):
        pieces = []
        start = 0
        for gap in range(n - 1):
            if cuts >> gap & 1:
                pieces.append(num[start:gap + 1])
                start = gap + 1
        pieces.append(num[start:])
        if any(piece != str(int(piece)) or int(piece) >= LIMIT for piece in pieces):
            continue
        values = [int(piece) for piece in pieces]
        if len(values) >= 3 and all(values[i] + values[i + 1] == values[i + 2] for i in range(len(values) - 2)):
            return values
    return []
