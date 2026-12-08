def merge_triplets(triplets: list[list[int]], target: list[int]) -> bool:
    # Wrong on purpose: each spot is checked on its own, ignoring triplets that overshoot elsewhere.
    for spot in range(3):
        if not any(t[spot] == target[spot] for t in triplets):
            return False
    return True
