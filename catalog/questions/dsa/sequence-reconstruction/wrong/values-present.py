def sequence_reconstruction(nums: list[int], sequences: list[list[int]]) -> bool:
    # Wrong on purpose: checks each list fits inside nums and every value shows up, never uniqueness.
    where = {v: i for i, v in enumerate(nums)}
    seen = set()
    for seq in sequences:
        for i, v in enumerate(seq):
            seen.add(v)
            if i > 0 and where[seq[i - 1]] > where[v]:
                return False
    return len(seen) == len(nums)
