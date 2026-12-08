def count_pops(strengths: list[int]) -> int:
    stack = []
    total = 0
    for value in strengths:
        while stack and stack[-1] <= value:
            stack.pop()
            total += 1
        stack.append(value)
    return total
