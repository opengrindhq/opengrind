def good_triplets(nums1, nums2):
    n = len(nums1)
    pos1 = [0] * n
    pos2 = [0] * n
    for i, v in enumerate(nums1):
        pos1[v] = i
    for i, v in enumerate(nums2):
        pos2[v] = i
    total = 0
    for y in range(n):
        left = sum(1 for x in range(n) if pos1[x] < pos1[y] and pos2[x] < pos2[y])
        right = sum(1 for z in range(n) if pos1[z] > pos1[y] and pos2[z] > pos2[y])
        total += left * right
    return total
