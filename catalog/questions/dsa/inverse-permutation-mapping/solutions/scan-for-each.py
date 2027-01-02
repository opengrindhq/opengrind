def find_positions(a: list[int], b: list[int]) -> list[int]:
    result = []
    for value in a:
        j = 0
        while b[j] != value:
            j += 1
        position = j + 1
        result.append(position)
    return result
