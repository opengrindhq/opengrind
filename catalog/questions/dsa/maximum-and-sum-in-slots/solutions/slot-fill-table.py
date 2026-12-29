def max_and_sum(nums: list[int], num_slots: int) -> int:
    states = 3 ** num_slots
    # A state is a base-3 number: digit k is how many numbers slot k + 1 holds (0, 1 or 2).
    # best[state] is the highest score that fills the slots this way, or -1 if nothing does yet.
    best = [-1] * states
    best[0] = 0
    for x in nums:
        nxt = [-1] * states  # a fresh table, so x is placed exactly once
        for state in range(states):
            if best[state] < 0:
                continue
            weight = 1
            for slot in range(1, num_slots + 1):
                if (state // weight) % 3 < 2:  # this slot has a free place
                    target = state + weight
                    gain = x & slot
                    total = best[state] + gain
                    before = nxt[target]
                    nxt[target] = kept = max(before, total)
                weight *= 3
        best = nxt
    return max(best)
