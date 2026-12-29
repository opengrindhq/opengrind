def find_triplets(nums: list[int]) -> list[list[int]]:
    vals = sorted(set(nums))
    squares = [v * v for v in vals]
    result = []
    for k in range(len(vals)):
        c, c2 = vals[k], squares[k]
        i, j = 0, k - 1
        while i < j:
            a, b = vals[i], vals[j]
            s = squares[i] + squares[j]
            if s == c2:
                result.append([a, b, c])
                i += 1
                j -= 1
            elif s < c2:
                i += 1
            else:
                j -= 1
    return result
