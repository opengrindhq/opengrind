def total_steps(nums: list[int]) -> int:
    arr = list(nums)
    steps = 0
    while True:
        # An element survives the step unless it is smaller than the element before it in the current array.
        kept = [value for i, value in enumerate(arr) if i == 0 or value >= arr[i - 1]]
        if len(kept) == len(arr):
            return steps
        arr = kept
        steps += 1
