def count_operations(num1: int, num2: int) -> int:
    count = 0
    while num1 and num2:
        if num1 >= num2:
            # The smaller number is taken away num1 // num2 times before the larger drops below it.
            count += num1 // num2
            num1 %= num2
        else:
            count += num2 // num1
            num2 %= num1
    return count
