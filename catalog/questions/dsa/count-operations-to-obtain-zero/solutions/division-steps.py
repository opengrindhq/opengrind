def count_operations(num1: int, num2: int) -> int:
    count = 0
    while num1 and num2:
        if num1 >= num2:
            # The smaller number fits this many times: one operation for each.
            times = num1 // num2
            num1 %= num2
        else:
            times = num2 // num1
            num2 %= num1
        count += times
    return count
