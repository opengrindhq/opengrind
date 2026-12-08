def find_in_mountain_array(target, mountain_arr):
    # Wrong on purpose: reads every index from the left, so long arrays go past the call limit.
    for k in range(mountain_arr.length()):
        if mountain_arr.get(k) == target:
            return k
    return -1
