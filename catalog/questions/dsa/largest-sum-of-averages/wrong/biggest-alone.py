def largest_sum_of_averages(nums: list[int], k: int) -> float:
    # Wrong on purpose: the k - 1 largest values each form a group, and the rest form one group.
    order = sorted(range(len(nums)), key=lambda i: -nums[i])
    alone = set(order[: k - 1])
    rest = [nums[i] for i in range(len(nums)) if i not in alone]
    score = float(sum(nums[i] for i in alone))
    if rest:
        score += sum(rest) / len(rest)
    return score
