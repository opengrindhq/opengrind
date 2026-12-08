def merge_triplets(triplets: list[list[int]], target: list[int]) -> bool:
    # Wrong on purpose: only a triplet that already equals the target counts.
    return target in triplets
