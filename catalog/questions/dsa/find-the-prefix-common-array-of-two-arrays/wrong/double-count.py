def find_the_prefix_common_array(a: list[int], b: list[int]) -> list[int]:
    # Wrong on purpose: checks both new values against the other list and counts both, even when they are equal.
    n = len(a)
    in_a = [False] * (n + 1)
    in_b = [False] * (n + 1)
    common = 0
    result = []
    for x, y in zip(a, b):
        in_a[x] = True
        in_b[y] = True
        if in_b[x]:
            common += 1
        if in_a[y]:
            common += 1
        result.append(common)
    return result
