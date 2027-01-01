def is_fascinating(n: int) -> bool:
    doubled = 2 * n
    tripled = 3 * n
    joined = str(n) + str(doubled) + str(tripled)
    if len(joined) != 9:
        return False
    for digit in range(1, 10):
        count = 0
        for character in joined:
            if character == str(digit):
                count += 1
        if count != 1:
            return False
    return True
