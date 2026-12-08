def find_positions(a: list[int], b: list[int]) -> list[int]:
    return [b.index(value) + 1 for value in a]
