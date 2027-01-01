def count_pairs(nums: list[int]) -> int:
    # options[k] is the number itself (no swap) plus every value one digit swap can make.
    options = [{x} for x in nums]
    for k in range(len(nums)):
        digits = list(str(nums[k]))
        for a in range(len(digits) - 1):
            for b in range(a + 1, len(digits)):
                swapped = digits[:]
                swapped[a], swapped[b] = swapped[b], swapped[a]
                value = int("".join(swapped))
                options[k].add(value)

    count = 0
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            x, y = nums[i], nums[j]
            from_x, from_y = options[i], options[j]
            # One swap on either side is enough; a swap on both sides is not allowed.
            if y in from_x or x in from_y:
                count += 1
    return count
