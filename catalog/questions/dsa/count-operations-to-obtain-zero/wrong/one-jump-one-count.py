def count_operations(num1: int, num2: int) -> int:
    # Wrong on purpose: jumps straight to the remainder, but counts each jump as one operation.
    count = 0
    while num1 and num2:
        if num1 >= num2:
            num1 %= num2
        else:
            num2 %= num1
        count += 1
    return count
