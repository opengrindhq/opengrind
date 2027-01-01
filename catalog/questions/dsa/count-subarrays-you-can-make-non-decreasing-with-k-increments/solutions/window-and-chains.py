def count_non_decreasing_subarrays(nums, k):
    n = len(nums)
    # next_greater[i]: first index after i holding a larger value (n if there is none).
    next_greater = [n] * n
    stack = []
    for i, value in enumerate(nums):
        while stack and nums[stack[-1]] < value:
            next_greater[stack.pop()] = i
        stack.append(i)
    # chain[i]: the running highs from i to the end, added up.
    chain = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        stop = next_greater[i]
        own = nums[i] * (stop - i)  # nums[i] stays the highest until stop
        chain[i] = own + chain[stop]
    prefix = [0] * (n + 1)
    for j, value in enumerate(nums):
        prefix[j + 1] = prefix[j] + value

    total = 0
    left = 0
    window = []  # indices that can still be the highest, values never rising; live ones start at head
    head = 0
    for right in range(n):
        while len(window) > head and nums[window[-1]] < nums[right]:
            window.pop()
        window.append(right)
        while True:
            while window[head] < left:
                head += 1
            peak = window[head]
            high = nums[peak]
            before = chain[left] - chain[peak]  # running highs from left up to the peak
            flat = high * (right - peak + 1)  # from the peak on, the high stays the same
            values = prefix[right + 1] - prefix[left]
            cost = before + flat - values
            if cost <= k:
                break
            gone = left  # left and every later right cost too much
            left = gone + 1
        count = right - left + 1  # left and every start after it
        total += count
    return total
