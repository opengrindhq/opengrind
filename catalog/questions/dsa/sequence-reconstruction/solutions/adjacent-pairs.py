def sequence_reconstruction(nums: list[int], sequences: list[list[int]]) -> bool:
    n = len(nums)
    seen = [False] * (n + 1)
    pairs = set()  # every two neighbours inside a list
    for seq in sequences:
        for j, value in enumerate(seq):
            seen[value] = True
            if j > 0:
                pairs.add((seq[j - 1], value))
    # A value no list mentions is not needed, so a shorter sequence than nums exists.
    if not all(seen[1:]):
        return False
    for i in range(n - 1):
        pair = (nums[i], nums[i + 1])
        # If it is in no list, no list holds both values, and the two could swap places.
        if pair not in pairs:
            return False
    return True
