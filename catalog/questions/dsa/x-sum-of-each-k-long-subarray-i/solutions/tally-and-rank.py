def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    answer = []
    for start in range(len(nums) - k + 1):
        counts = {}
        for i in range(start, start + k):
            value = nums[i]
            copies = counts.get(value, 0) + 1
            counts[value] = copies
        # Higher count first; on a tie, the bigger value first.
        ranked = sorted(counts, key=lambda v: (counts[v], v), reverse=True)
        total = 0
        for value in ranked[:x]:
            total += value * counts[value]
        answer.append(total)
    return answer
