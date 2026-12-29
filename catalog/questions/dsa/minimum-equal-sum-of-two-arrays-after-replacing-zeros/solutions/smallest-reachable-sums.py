def min_sum(nums1: list[int], nums2: list[int]) -> int:
    sum1, zeros1, sum2, zeros2 = 0, 0, 0, 0
    # low1 and low2: the least each list can reach, when every blank takes the value 1.
    for x in nums1:
        sum1 += x
        if x == 0:
            zeros1 += 1
        low1 = sum1 + zeros1
    for y in nums2:
        sum2 += y
        if y == 0:
            zeros2 += 1
        low2 = sum2 + zeros2
    # A list with no blanks is stuck at its sum, so that sum is the only one that can work.
    if zeros1 == 0 and zeros2 == 0:
        answer = sum1 if sum1 == sum2 else -1
    elif zeros1 == 0:
        answer = sum1 if sum1 >= low2 else -1
    elif zeros2 == 0:
        answer = sum2 if sum2 >= low1 else -1
    else:
        answer = max(low1, low2)
    return answer
