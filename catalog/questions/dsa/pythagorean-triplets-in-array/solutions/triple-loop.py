def find_triplets(nums: list[int]) -> list[list[int]]:
    vals = sorted(set(nums))
    squares = [v * v for v in vals]
    result = []
    for k in range(len(vals)):
        c, c2 = vals[k], squares[k]
        for i in range(k):
            for j in range(i + 1, k):
                if squares[i] + squares[j] == c2:
                    result.append([vals[i], vals[j], c])
    return result
