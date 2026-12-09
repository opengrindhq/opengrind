def chunk_array(nums: list[int], size: int) -> list[list[int]]:
    rest = list(nums)
    chunks = []
    while rest:
        chunks.append(rest[:size])
        # Copies everything that is left, every time.
        rest = rest[size:]
    return chunks
