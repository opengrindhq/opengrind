def permute(nums):
    # Wrong on purpose: swaps into place but never swaps back.
    result = []

    def extend(start):
        if start == len(nums):
            result.append(nums[:])
            return
        for i in range(start, len(nums)):
            nums[start], nums[i] = nums[i], nums[start]
            extend(start + 1)

    extend(0)
    return result
