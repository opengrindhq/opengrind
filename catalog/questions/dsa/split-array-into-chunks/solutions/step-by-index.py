def chunk_array(nums: list[int], size: int) -> list[list[int]]:
    # Slicing makes a new list and clips the end at len(nums) for us.
    return [nums[start:start + size] for start in range(0, len(nums), size)]
