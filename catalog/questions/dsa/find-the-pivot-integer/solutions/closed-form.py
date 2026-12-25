def pivot_integer(n: int) -> int:
    grand_total = n * (n + 1) // 2
    root = int(grand_total ** 0.5)
    while root * root > grand_total:
        root -= 1
    while (root + 1) * (root + 1) <= grand_total:
        root += 1
    return root if root * root == grand_total else -1
