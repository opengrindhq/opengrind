def verify_preorder(preorder: list[int]) -> bool:
    floor = 0  # every later number must be bigger than this
    stack = []  # numbers whose right side may still be open
    for value in preorder:
        if value < floor:
            return False
        while stack and stack[-1] < value:
            floor = stack.pop()
        stack.append(value)
    return True
