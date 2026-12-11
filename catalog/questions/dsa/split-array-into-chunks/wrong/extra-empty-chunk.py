def chunk_array(nums: list[int], size: int) -> list[list[int]]:
    # Wrong on purpose: always adds one more chunk for the remainder, even when there is none.
    return [nums[i * size:(i + 1) * size] for i in range(len(nums) // size + 1)]
