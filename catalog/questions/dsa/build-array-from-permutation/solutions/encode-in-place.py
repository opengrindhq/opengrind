def build_array(nums: list[int]) -> list[int]:
    n = len(nums)
    # Each slot keeps its original value below n and the answer above it.
    for i in range(n):
        nums[i] += n * (nums[nums[i]] % n)
    for i in range(n):
        nums[i] //= n
    return nums
