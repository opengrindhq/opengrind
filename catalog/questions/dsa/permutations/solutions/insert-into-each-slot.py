def permute(nums):
    perms = [[]]
    for value in nums:
        grown = []
        for perm in perms:
            for slot in range(len(perm) + 1):
                grown.append(perm[:slot] + [value] + perm[slot:])
        perms = grown
    return perms
