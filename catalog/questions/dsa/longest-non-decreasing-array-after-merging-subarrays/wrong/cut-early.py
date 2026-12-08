def longest_nondecreasing_length(nums):
    pieces = 0
    previous = 0
    running = 0
    for v in nums:
        running += v
        if running >= previous:
            pieces += 1
            previous = running
            running = 0
    return pieces
