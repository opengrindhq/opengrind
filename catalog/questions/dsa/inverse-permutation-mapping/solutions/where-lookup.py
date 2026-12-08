def find_positions(a: list[int], b: list[int]) -> list[int]:
    n = len(b)
    where = [0] * (n + 1)
    for j, value in enumerate(b):
        where[value] = j + 1
    return [where[value] for value in a]
