def chunk_array(nums: list[int], size: int) -> list[list[int]]:
    # Wrong on purpose: counts full chunks only, so a short last chunk is lost.
    n = len(nums)
    count = n // size
    chunks = []
    for i in range(count):
        start = i * size
        end = min(start + size, n)
        chunks.append(nums[start:end])
    return chunks
