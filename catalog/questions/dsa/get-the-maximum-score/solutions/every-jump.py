def max_sum(nums1, nums2):
    place = {
        1: {value: at for at, value in enumerate(nums1)},
        2: {value: at for at, value in enumerate(nums2)},
    }

    def follow(row, start):
        # The best a path can still collect, reading nums1 (row 1) or nums2 (row 2) from place start.
        nums = nums1 if row == 1 else nums2
        other = 3 - row
        total = 0
        rest = 0
        for at in range(start, len(nums)):
            value = nums[at]
            total += value
            if value in place[other]:
                stay = follow(row, at + 1)
                jump = follow(other, place[other][value] + 1)
                rest = max(stay, jump)
                break
        path = total + rest
        return path

    first = follow(1, 0)
    second = follow(2, 0)
    return max(first, second) % 1000000007
