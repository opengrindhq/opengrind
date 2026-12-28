def result_array(nums: list[int]) -> list[int]:
    arr1, arr2 = [nums[0]], [nums[1]]
    for i in range(2, len(nums)):
        x = nums[i]
        big1 = sum(1 for y in arr1 if y > x)
        big2 = sum(1 for y in arr2 if y > x)
        if big1 > big2 or (big1 == big2 and len(arr1) <= len(arr2)):
            arr1.append(x)
        else:
            arr2.append(x)
    return arr1 + arr2
