def sort_array(nums):
    arr = list(nums)
    n = len(arr)

    def sift_down(root, end):
        while True:
            child = 2 * root + 1
            if child >= end:
                return
            if child + 1 < end and arr[child + 1] > arr[child]:
                child += 1
            if arr[root] >= arr[child]:
                return
            arr[root], arr[child] = arr[child], arr[root]
            root = child

    # Arrange the whole list as a max-heap, starting from the last parent.
    for start in range(n // 2 - 1, -1, -1):
        sift_down(start, n)
    # Move the largest remaining value to the end, then fix the heap in the smaller prefix.
    for end in range(n - 1, 0, -1):
        arr[0], arr[end] = arr[end], arr[0]
        sift_down(0, end)
    return arr
