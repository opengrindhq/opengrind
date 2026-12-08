def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    answer = []
    for start in range(len(nums) - k + 1):
        counts = {}
        for value in nums[start:start + k]:
            counts[value] = counts.get(value, 0) + 1
        # Higher count first; on a tie, the bigger value first.
        ranked = sorted(counts, key=lambda v: (counts[v], v), reverse=True)
        answer.append(sum(v * counts[v] for v in ranked[:x]))
    return answer
