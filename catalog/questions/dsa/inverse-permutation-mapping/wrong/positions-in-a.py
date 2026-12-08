def find_positions(a: list[int], b: list[int]) -> list[int]:
    # Wrong on purpose: the table is filled from a instead of b.
    n = len(a)
    where = [0] * (n + 1)
    for i, value in enumerate(a):
        where[value] = i + 1
    return [where[value] for value in a]
