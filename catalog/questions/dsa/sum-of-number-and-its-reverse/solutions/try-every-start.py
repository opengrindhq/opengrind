def sum_of_number_and_reverse(num: int) -> bool:
    for x in range(num + 1):
        backwards = str(x)[::-1]
        reverse = int(backwards)  # zeros at the front count for nothing: "01" is 1
        total = x + reverse
        if total == num:
            return True
    return False
