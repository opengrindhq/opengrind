def minimum_operations(nums: list[int], target: list[int]) -> int:
    n = len(nums)
    now = nums[:]
    moves = 0
    for start in range(n):
        while now[start] != target[start]:
            step = 1 if now[start] < target[start] else -1
            # Stretch the run over every neighbor that still has to go the same way.
            end = start
            while end + 1 < n and (target[end + 1] - now[end + 1]) * step > 0:
                end += 1
            for i in range(start, end + 1):
                now[i] += step
            moves += 1
    return moves
