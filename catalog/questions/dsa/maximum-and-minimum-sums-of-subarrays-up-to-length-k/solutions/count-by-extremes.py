def min_max_subarray_sum(nums: list[int], k: int) -> int:
    n = len(nums)
    room = k - 1  # a part may hold this many values besides the one we count for

    # Ways to go x steps left and y steps right with x + y <= m.
    pairs = lambda m: (m + 1) * (m + 2) // 2 if m >= 0 else 0

    def reach(role):
        # For each position: how many starts and how many ends keep its value the largest (or smallest).
        # An equal value stops the reach on the left only, so each part belongs to its leftmost one.
        is_max = role == "largest"
        starts, ends = [0] * n, [0] * n
        stack = []
        for i in range(n):
            while stack and (nums[stack[-1]] < nums[i] if is_max else nums[stack[-1]] > nums[i]):
                stack.pop()
            before = stack[-1] if stack else -1
            stack.append(i)
            left = i - before
            starts[i] = left
        stack = []
        for i in range(n - 1, -1, -1):
            while stack and (nums[stack[-1]] <= nums[i] if is_max else nums[stack[-1]] >= nums[i]):
                stack.pop()
            after = stack[-1] if stack else n
            stack.append(i)
            right = after - i
            ends[i] = right
        return starts, ends

    every = pairs(room)
    total = 0
    for role in ("largest", "smallest"):
        starts, ends = reach(role)
        for i in range(n):
            value, a, b = nums[i], starts[i], ends[i]
            too_left, too_right = pairs(room - a), pairs(room - b)
            both = pairs(room - a - b)  # taken away twice, so added back once
            count = every - too_left - too_right + both
            added = value * count
            total += added
    return total
