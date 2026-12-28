def distance(nums: list[int]) -> list[int]:
    positions = {}  # value -> its positions, in increasing order
    for j, value in enumerate(nums):
        positions.setdefault(value, []).append(j)
    arr = [0] * len(nums)
    for group in positions.values():
        m = len(group)
        total = sum(group)
        before = 0  # the sum of the positions already passed in this group
        for p, i in enumerate(group):
            ahead = m - 1 - p  # p positions are passed, this many are still ahead
            after = total - before - i  # the sum of the positions still ahead
            left_block = p * i
            right_block = ahead * i
            left = left_block - before
            right = after - right_block
            arr[i] = left + right
            before += i
    return arr
