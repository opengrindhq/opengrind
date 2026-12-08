def is_perfect_square(num: int) -> bool:
    # Wrong on purpose: the largest possible root is taken as half of num.
    low, high = 1, num // 2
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
