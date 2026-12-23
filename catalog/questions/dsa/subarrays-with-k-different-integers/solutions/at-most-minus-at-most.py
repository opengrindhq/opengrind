def subarrays_with_k_distinct(nums, k):
    def at_most(limit):
        if limit == 0:
            return 0
        counts = {}
        left = 0
        total = 0
        for right, value in enumerate(nums):
            counts[value] = counts.get(value, 0) + 1
            while len(counts) > limit:
                out = nums[left]
                counts[out] -= 1
                if counts[out] == 0:
                    del counts[out]
                left += 1
            width = right - left + 1  # every start from left to right fits
            total += width
        return total

    at_most_k = at_most(k)
    fewer = at_most(k - 1)
    return at_most_k - fewer
