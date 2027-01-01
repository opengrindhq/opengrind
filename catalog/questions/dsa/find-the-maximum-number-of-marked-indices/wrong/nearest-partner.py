def max_num_of_marked_indices(nums: list[int]) -> int:
    values = sorted(nums)
    marked = [False] * len(values)
    partner = 0
    for i in range(len(values)):
        if marked[i]:
            continue
        partner = max(partner, i + 1)
        while partner < len(values) and 2 * values[i] > values[partner]:
            partner += 1
        if partner == len(values):
            break
        marked[i] = marked[partner] = True
        partner += 1
    return 2 * (sum(marked) // 2)
