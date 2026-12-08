def k_length_apart(nums: list[int], k: int) -> bool:
    ones = [i for i, v in enumerate(nums) if v == 1]
    for a in range(len(ones)):
        for b in range(a + 1, len(ones)):
            # Every pair is checked. If the neighbours pass, every pair passes too.
            if ones[b] - ones[a] - 1 < k:
                return False
    return True
