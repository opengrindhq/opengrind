def good_triplets(nums1, nums2):
    n = len(nums1)
    pos1 = [0] * n
    pos2 = [0] * n
    for i in range(n):
        pos1[nums1[i]] = i
        pos2[nums2[i]] = i
    total = 0
    for mid in range(n):
        before = []  # values that come before mid in both arrays
        after = []  # values that come after mid in both arrays
        for v in range(n):
            if pos1[v] < pos1[mid] and pos2[v] < pos2[mid]:
                before.append(v)
            elif pos1[v] > pos1[mid] and pos2[v] > pos2[mid]:
                after.append(v)
        left = len(before)
        right = len(after)
        total += left * right
    return total
