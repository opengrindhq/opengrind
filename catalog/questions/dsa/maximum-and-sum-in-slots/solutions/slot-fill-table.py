def max_and_sum(nums: list[int], num_slots: int) -> int:
    # A state is a base-3 number: digit k is how many numbers slot k + 1 holds (0, 1 or 2).
    best = {0: 0}
    for x in nums:
        nxt = {}
        for state, score in best.items():
            weight = 1
            for slot in range(1, num_slots + 1):
                if (state // weight) % 3 < 2:
                    new_state = state + weight
                    new_score = score + (x & slot)
                    if new_score > nxt.get(new_state, -1):
                        nxt[new_state] = new_score
                weight *= 3
        best = nxt
    return max(best.values())
