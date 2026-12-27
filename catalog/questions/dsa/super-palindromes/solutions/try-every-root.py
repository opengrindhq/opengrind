def superpalindromes_in_range(left: str, right: str) -> int:
    low, high = int(left), int(right)
    count = 0
    root = 1
    while root * root <= high:
        square = root * root
        root_same = str(root) == str(root)[::-1]
        square_same = str(square) == str(square)[::-1]
        if square >= low and root_same and square_same:
            count += 1
        root += 1
    return count
