def valid_partition(nums):
    n = len(nums)
    # Start positions still to try. Every choice is explored; nothing is remembered.
    todo = [0]
    while todo:
        start = todo.pop()
        if start == n:
            return True
        if start + 2 <= n and nums[start] == nums[start + 1]:
            todo.append(start + 2)
        if start + 3 <= n:
            a, b, c = nums[start], nums[start + 1], nums[start + 2]
            if (a == b == c) or (b == a + 1 and c == b + 1):
                todo.append(start + 3)
    return False
