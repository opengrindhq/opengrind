def verify_preorder(preorder: list[int]) -> bool:
    floor = 0  # every later number must be bigger than this
    stack = []  # numbers whose left side can still grow, smallest on top
    for value in preorder:
        if value < floor:
            return False
        while stack and stack[-1] < value:
            floor = stack.pop()  # its left side is over
        stack.append(value)
    return True
