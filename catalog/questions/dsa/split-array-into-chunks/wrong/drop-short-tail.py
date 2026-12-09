def chunk_array(nums: list[int], size: int) -> list[list[int]]:
    # Wrong on purpose: counts full chunks only, so a short last chunk is lost.
    return [nums[i * size:(i + 1) * size] for i in range(len(nums) // size)]
