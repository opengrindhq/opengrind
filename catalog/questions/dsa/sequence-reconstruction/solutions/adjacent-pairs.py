def sequence_reconstruction(nums: list[int], sequences: list[list[int]]) -> bool:
    n = len(nums)
    pairs = set()
    seen = [False] * (n + 1)
    for seq in sequences:
        for i, v in enumerate(seq):
            seen[v] = True
            if i > 0:
                pairs.add((seq[i - 1], v))
    if not all(seen[1:]):
        return False
    # Every neighbouring pair of nums must be stated directly, or the two could swap places.
    return all((nums[i], nums[i + 1]) in pairs for i in range(n - 1))
