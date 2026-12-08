def can_be_equal(target, arr):
    # Wrong on purpose: only tries arr as it is and after one reversal.
    if arr == target:
        return True
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n + 1):
            if arr[:i] + arr[i:j][::-1] + arr[j:] == target:
                return True
    return False
