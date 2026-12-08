def count_pops(strengths: list[int]) -> int:
    # Wrong on purpose: only pops pulses strictly weaker than the incoming one.
    stack = []
    total = 0
    for value in strengths:
        while stack and stack[-1] < value:
            stack.pop()
            total += 1
        stack.append(value)
    return total
