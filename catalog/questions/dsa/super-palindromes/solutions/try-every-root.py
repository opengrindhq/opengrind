def superpalindromes_in_range(left: str, right: str) -> int:
    low, high = int(left), int(right)
    count = 0
    root = 1
    while root * root <= high:
        square = root * root
        if square >= low and str(root) == str(root)[::-1] and str(square) == str(square)[::-1]:
            count += 1
        root += 1
    return count
