def find_triplets(nums: list[int]) -> list[list[int]]:
    values = sorted(set(nums))
    n = len(values)
    result = []
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                a, b, c = values[i], values[j], values[k]
                if a * a + b * b == c * c:
                    result.append([a, b, c])
    return result
