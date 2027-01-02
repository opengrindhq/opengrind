def equal_split_cuts(text: str) -> list[int]:
    n = len(text)
    total_a = text.count('a')
    half_a = total_a // 2
    half_b = (n - total_a) // 2
    for i in range(n + 1):
        for j in range(i + 1, n + 1):
            piece = text[i:j]
            a = piece.count('a')
            b = len(piece) - a
            if a == half_a and b == half_b:
                return [i, j]
    return []
