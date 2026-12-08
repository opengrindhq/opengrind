def result_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: a tie in the counts always sends the element to arr1, whatever the lengths.
    arr1, arr2 = [nums[0]], [nums[1]]
    for x in nums[2:]:
        big1 = sum(1 for y in arr1 if y > x)
        big2 = sum(1 for y in arr2 if y > x)
        if big1 >= big2:
            arr1.append(x)
        else:
            arr2.append(x)
    return arr1 + arr2
