def missing_number(nums):
    nums.sort()  # in place: the values now run up from the smallest
    for i, v in enumerate(nums):
        if v != i:  # position i should hold i; it holds more, so i is the hole
            return i
    return len(nums)  # every position held its own number, so n is the one missing
