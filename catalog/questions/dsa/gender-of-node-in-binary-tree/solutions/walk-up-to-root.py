def node_gender(n: int, k: int) -> str:
    # False: the answer equals the gender of the node we stand on. True: it is the opposite.
    flipped = False
    while n > 1:
        if k % 2 == 0:  # a right child, the opposite of its parent
            flipped = not flipped
        k = (k + 1) // 2  # the parent's position
        n -= 1
    return "F" if flipped else "M"
