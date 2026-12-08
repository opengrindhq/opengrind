def is_three(n):
    # Wrong on purpose: any perfect square is accepted.
    root = 0
    while (root + 1) * (root + 1) <= n:
        root += 1
    return root * root == n
