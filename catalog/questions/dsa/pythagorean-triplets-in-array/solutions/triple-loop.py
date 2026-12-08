def find_triplets(nums: list[int]) -> list[list[int]]:
    vals = sorted(set(nums))
    result = []
    n = len(vals)
    for k in range(n):
        for i in range(k):
            for j in range(i + 1, k):
                if vals[i] ** 2 + vals[j] ** 2 == vals[k] ** 2:
                    result.append([vals[i], vals[j], vals[k]])
    return result
