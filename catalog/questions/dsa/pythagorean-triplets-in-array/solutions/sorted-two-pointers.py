def find_triplets(nums: list[int]) -> list[list[int]]:
    vals = sorted(set(nums))
    result = []
    for k in range(len(vals)):
        c = vals[k]
        c2 = c * c
        i, j = 0, k - 1
        while i < j:
            s = vals[i] * vals[i] + vals[j] * vals[j]
            if s == c2:
                result.append([vals[i], vals[j], c])
                i += 1
                j -= 1
            elif s < c2:
                i += 1
            else:
                j -= 1
    return result
