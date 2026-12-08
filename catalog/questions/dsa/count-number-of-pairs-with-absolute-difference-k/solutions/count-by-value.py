def count_k_difference(nums: list[int], k: int) -> int:
    freq: dict[int, int] = {}
    for x in nums:
        freq[x] = freq.get(x, 0) + 1
    # Only a value and the value k above it can pair; each such pair is counted once, from the smaller value.
    return sum(c * freq.get(v + k, 0) for v, c in freq.items())
