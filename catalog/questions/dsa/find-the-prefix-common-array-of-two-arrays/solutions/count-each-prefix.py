def find_the_prefix_common_array(a: list[int], b: list[int]) -> list[int]:
    result = []
    for i in range(len(a)):
        shared = set(a[: i + 1]) & set(b[: i + 1])
        result.append(len(shared))
    return result
