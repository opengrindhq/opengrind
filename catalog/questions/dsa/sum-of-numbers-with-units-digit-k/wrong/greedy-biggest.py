def minimum_numbers(num: int, k: int) -> int:
    # Wrong on purpose: keep taking the largest number that ends in k and still fits.
    if num == 0:
        return 0
    smallest = 10 if k == 0 else k
    count = 0
    while num > 0:
        biggest = num - (num - k) % 10
        if biggest < smallest:
            return -1
        num -= biggest
        count += 1
    return count
