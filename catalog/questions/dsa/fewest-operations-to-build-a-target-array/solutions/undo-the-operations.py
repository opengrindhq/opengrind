def min_operations(nums):
    left = list(nums)
    adds = 0
    doublings = 0
    while max(left) > 0:
        # A doubling leaves every entry even, so an odd entry was added to since. Undo that add.
        odd = [x % 2 for x in left]
        adds += sum(odd)
        even = [x - x % 2 for x in left]
        left = even
        if max(even) > 0:
            # Every entry is even, so undo one doubling of the whole array.
            left = [x // 2 for x in even]
            doublings += 1
    return adds + doublings
