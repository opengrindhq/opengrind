def can_be_equal(target, arr):
    sorted_target = sorted(target)
    sorted_arr = sorted(arr)
    for i in range(len(sorted_target)):
        if sorted_target[i] != sorted_arr[i]:
            return False
    return True
