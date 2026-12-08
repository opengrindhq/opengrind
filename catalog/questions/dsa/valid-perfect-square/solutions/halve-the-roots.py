def is_perfect_square(num: int) -> bool:
    low, high = 1, num
    while low <= high:
        mid = (low + high) // 2
        square = mid * mid
        if square == num:
            return True
        if square < num:
            low = mid + 1
        else:
            high = mid - 1
    return False
