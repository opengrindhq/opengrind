NONE = float("-inf")


def largest_balanced_sum(nums):
    adjusted = [v - i for i, v in enumerate(nums)]
    ranks = {a: r for r, a in enumerate(sorted(set(adjusted)), 1)}
    size = len(ranks)
    tree = [NONE] * (size + 1)
    answer = None
    for i, v in enumerate(nums):
        rank = ranks[adjusted[i]]
        before = NONE
        j = rank
        while j > 0:
            before = max(before, tree[j])
            j -= j & -j
        total = v + max(0, before)
        j = rank
        while j <= size:
            tree[j] = max(tree[j], total)
            j += j & -j
        answer = total if answer is None else max(answer, total)
    return answer
