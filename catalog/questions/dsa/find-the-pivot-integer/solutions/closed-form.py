def pivot_integer(n: int) -> int:
    total = n * (n + 1) // 2
    root = int(total ** 0.5)
    while root * root > total:
        root -= 1
    while (root + 1) * (root + 1) <= total:
        root += 1
    return root if root * root == total else -1
