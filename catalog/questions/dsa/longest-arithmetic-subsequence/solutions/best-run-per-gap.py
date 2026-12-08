def longest_arith_seq_length(nums: list[int]) -> int:
    best = 2  # nums has at least two numbers, and any two of them form a run
    # runs[i] maps each step to the longest run that ends at position i with that step.
    runs: list[dict[int, int]] = []
    for j, later in enumerate(nums):
        here: dict[int, int] = {}
        for i in range(j):
            step = later - nums[i]
            # Extend a run that already ends at i with this step, or start a pair.
            length = runs[i].get(step, 1) + 1
            here[step] = max(here.get(step, 0), length)
        runs.append(here)
        best = max(best, max(here.values(), default=0))
    return best
