def beautiful_splits(nums: list[int]) -> int:
    n = len(nums)
    if n < 3:
        return 0
    # z[i]: how many elements from position i on match the start of nums
    z = [0] * n
    z[0] = n
    left = right = 0  # the box: the match found so far that reaches furthest right
    for i in range(1, n):
        known = 0
        if i < right:
            twin = i - left  # the same place at the start of nums
            room = right - i  # elements left in the box
            known = min(room, z[twin])
        z[i] = known
        while i + z[i] < n and nums[z[i]] == nums[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    count = 0
    for second in range(1, n - 1):  # the length of nums2
        run = 0  # matches in a row between nums and nums moved by second
        for first in range(n - second - 1, 0, -1):  # the length of nums1
            last = first + second  # where nums3 starts
            if nums[first] == nums[last]:
                run += 1
            else:
                run = 0
            # z[first] >= first: nums1 fits. run >= second: nums2 fits. A cut counts once even when both hold.
            if run >= second or (first <= second and z[first] >= first):
                count += 1
    return count
