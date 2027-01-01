def closest_squares(numbers: list[int]) -> list[list[int]]:
    result = []
    for n in numbers:
        root = 0
        square = 0
        best_root = 0
        best_gap = n
        while square < n:
            root += 1
            square = root * root
            gap = abs(n - square)
            if gap < best_gap:
                best_root = root
                best_gap = gap
        result.append([best_root * best_root, best_gap])
    return result
