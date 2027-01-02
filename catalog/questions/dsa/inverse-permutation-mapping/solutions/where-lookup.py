def find_positions(a: list[int], b: list[int]) -> list[int]:
    n = len(b)
    where = [0] * (n + 1)
    for j, value in enumerate(b):
        position = j + 1
        where[value] = position
    result = []
    for wanted in a:
        answer = where[wanted]
        result.append(answer)
    return result
