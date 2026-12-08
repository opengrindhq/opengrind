def construct2_d_array(original: list[int], m: int, n: int) -> list[list[int]]:
    if len(original) != m * n:
        return []
    return [original[i * n:(i + 1) * n] for i in range(m)]
