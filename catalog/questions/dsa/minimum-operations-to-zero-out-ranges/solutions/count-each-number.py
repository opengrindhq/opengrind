def min_operations(queries: list[list[int]]) -> int:
    answer = 0
    for low, high in queries:
        divisions = 0
        for x in range(low, high + 1):
            y = x
            while y > 0:
                y //= 4
                divisions += 1
        operations = (divisions + 1) // 2  # two divisions each, an odd one alone
        answer += operations
    return answer
