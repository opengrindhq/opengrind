def construct2_d_array(original: list[int], m: int, n: int) -> list[list[int]]:
    # Wrong on purpose: only checks that there are enough elements, so extra ones are silently dropped.
    if len(original) < m * n:
        return []
    return [original[i * n:(i + 1) * n] for i in range(m)]
