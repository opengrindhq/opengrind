def chunk_array(nums: list[int], size: int) -> list[list[int]]:
    # Wrong on purpose: always adds one more chunk for the elements left over, even when there are none.
    n = len(nums)
    count = n // size + 1
    chunks = []
    for i in range(count):
        start = i * size
        end = min(start + size, n)
        chunks.append(nums[start:end])
    return chunks
