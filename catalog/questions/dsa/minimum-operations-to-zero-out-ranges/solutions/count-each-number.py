def min_operations(queries: list[list[int]]) -> int:
    answer = 0
    for low, high in queries:
        digits = 0
        for x in range(low, high + 1):
            y = x
            while y:
                y //= 4
                digits += 1
        answer += (digits + 1) // 2
    return answer
