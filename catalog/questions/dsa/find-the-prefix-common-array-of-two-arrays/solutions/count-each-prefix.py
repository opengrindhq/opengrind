def find_the_prefix_common_array(a: list[int], b: list[int]) -> list[int]:
    result = []
    for i in range(len(a)):
        first_a = set(a[: i + 1])
        first_b = set(b[: i + 1])
        shared = first_a & first_b
        result.append(len(shared))
    return result
