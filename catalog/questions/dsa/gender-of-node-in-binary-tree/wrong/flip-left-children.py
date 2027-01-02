def node_gender(n: int, k: int) -> str:
    # Wrong on purpose: flips at odd positions, the left children, instead of even ones.
    flipped = False
    while n > 1:
        if k % 2 == 1:
            flipped = not flipped
        k = (k + 1) // 2
        n -= 1
    return 'F' if flipped else 'M'
