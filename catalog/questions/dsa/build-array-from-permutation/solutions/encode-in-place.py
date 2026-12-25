def build_array(nums: list[int]) -> list[int]:
    n = len(nums)
    # Each slot becomes its old value plus n times its answer.
    for i in range(n):
        named = nums[i]
        # The remainder by n is the old value, even in a slot that has already changed.
        answer = nums[named] % n
        nums[i] = both = nums[i] + n * answer
    # Dividing by n drops the old value and leaves the answer.
    for i in range(n):
        nums[i] //= n
    return nums
