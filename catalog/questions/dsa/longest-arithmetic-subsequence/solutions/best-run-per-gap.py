def longest_arith_seq_length(nums: list[int]) -> int:
    best = 2  # nums has at least two numbers, and any two of them form a run
    # runs[i] maps each step to the longest run that ends at position i with that step.
    runs: list[dict[int, int]] = []
    for j in range(len(nums)):
        here: dict[int, int] = {}
        runs.append(here)
        for i in range(j):
            step = nums[j] - nums[i]
            before = runs[i].get(step, 1)  # no run at i with this step: nums[i] alone counts 1
            length = before + 1
            kept = here.get(step, 0)  # an equal number earlier may have given this step already
            here[step] = max(kept, length)
            best = max(best, here[step])
    return best
