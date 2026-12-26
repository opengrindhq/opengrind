def chunk_array(nums: list[int], size: int) -> list[list[int]]:
    n = len(nums)
    chunks = []
    for start in range(0, n, size):
        # The last chunk may reach past the array, so its end is the length.
        end = min(start + size, n)
        chunks.append(nums[start:end])
    return chunks
