def count_k_difference(nums: list[int], k: int) -> int:
    copies: dict[int, int] = {}
    for x in nums:
        copies[x] = copies.get(x, 0) + 1
    pairs = 0
    for value, count in copies.items():
        # Look only k above, never k below: each pair is counted once, from its smaller value.
        partner = value + k
        matches = copies.get(partner, 0)
        added = count * matches
        pairs += added
    return pairs
