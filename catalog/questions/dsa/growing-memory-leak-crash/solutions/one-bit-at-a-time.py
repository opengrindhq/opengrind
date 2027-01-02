def mem_leak(memory1: int, memory2: int) -> list[int]:
    second = 1
    while max(memory1, memory2) >= second:
        stick = 1 if memory1 >= memory2 else 2
        taken = 0
        while taken < second:
            if stick == 1:
                memory1 -= 1
            else:
                memory2 -= 1
            taken += 1
        second += 1
    return [second, memory1, memory2]
