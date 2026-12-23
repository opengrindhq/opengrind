def rotate(nums: list[int], k: int) -> None:
    for move in range(1, k + 1):
        value = nums.pop()  # the last value
        nums.insert(0, value)  # every other value slides one place along
