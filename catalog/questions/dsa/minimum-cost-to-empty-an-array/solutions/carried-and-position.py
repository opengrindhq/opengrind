def min_cost(nums: list[int]) -> int:
    n = len(nums)
    # later[j][c + 1]: the cheapest total for the rest, when the untouched elements start at j
    # and the carried element is at index c (-1 for none).
    later = [None] * (n + 4)
    for j in range(n, -1, -1):
        row = [0] * (j + 1)
        tail = n - j
        for c in range(-1, j):
            if c < 0:
                if tail == 0:
                    v = 0
                elif tail < 3:
                    v = max(nums[j:])
                else:
                    r3 = later[j + 3]
                    pay_front = max(nums[j + 1], nums[j + 2])
                    pay_middle = max(nums[j], nums[j + 2])
                    pay_last = max(nums[j], nums[j + 1])
                    leave_front = pay_front + r3[j + 1]
                    leave_middle = pay_middle + r3[j + 2]
                    leave_last = pay_last + r3[j + 3]
                    v = min(leave_front, leave_middle, leave_last)
            else:
                if tail == 0:
                    v = nums[c]
                elif tail == 1:
                    v = max(nums[c], nums[j])
                else:
                    r2 = later[j + 2]
                    pay_front = max(nums[j], nums[j + 1])
                    pay_middle = max(nums[c], nums[j + 1])
                    pay_last = max(nums[c], nums[j])
                    leave_front = pay_front + r2[c + 1]
                    leave_middle = pay_middle + r2[j + 1]
                    leave_last = pay_last + r2[j + 2]
                    v = min(leave_front, leave_middle, leave_last)
            row[c + 1] = v
        later[j] = row
    return later[0][0]
