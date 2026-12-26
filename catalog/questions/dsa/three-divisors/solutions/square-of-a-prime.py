def is_three(n):
    root = 0
    while (root + 1) * (root + 1) <= n:
        root += 1
    if root * root != n or root < 2:
        return False
    for d in range(2, root):
        remainder = root % d
        if remainder == 0:
            return False
    return True
