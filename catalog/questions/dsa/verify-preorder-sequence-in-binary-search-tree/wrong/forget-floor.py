def verify_preorder(preorder: list[int]) -> bool:
    # Wrong on purpose: the floor is never moved, so a number that belongs to a finished side is accepted.
    floor = 0
    stack = []
    for value in preorder:
        if value < floor:
            return False
        while stack and stack[-1] < value:
            stack.pop()
        stack.append(value)
    return True
