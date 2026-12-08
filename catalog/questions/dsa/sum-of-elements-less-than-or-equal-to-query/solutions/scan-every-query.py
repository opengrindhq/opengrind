def sum_at_most(arr: list[int], queries: list[int]) -> list[int]:
    return [sum(v for v in arr if v <= q) for q in queries]
