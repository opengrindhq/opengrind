def count_operations(num1: int, num2: int) -> int:
    # Wrong on purpose: each round takes a whole run of operations, but adds only 1 to the count.
    count = 0
    while num1 and num2:
        if num1 >= num2:
            num1 %= num2
        else:
            num2 %= num1
        count += 1
    return count
