def node_gender(n: int, k: int) -> str:
    flipped = False
    for _ in range(n - 1):
        if k % 2 == 0:
            flipped = not flipped
        k = (k + 1) // 2
    return 'F' if flipped else 'M'
