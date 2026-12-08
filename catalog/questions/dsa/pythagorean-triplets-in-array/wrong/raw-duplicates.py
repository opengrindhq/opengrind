def find_triplets(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: sorts the raw list and never removes repeated values.
    vals = sorted(nums)
    result = []
    for k in range(len(vals)):
        c2 = vals[k] * vals[k]
        i, j = 0, k - 1
        while i < j:
            s = vals[i] * vals[i] + vals[j] * vals[j]
            if s == c2:
                result.append([vals[i], vals[j], vals[k]])
                i += 1
                j -= 1
            elif s < c2:
                i += 1
            else:
                j -= 1
    return result
