def sort_even_odd(nums: list[int]) -> list[int]:
    result = list(nums)
    for start, descending in ((0, False), (1, True)):
        group = result[start::2]
        # Bubble sort the group: swap neighbours that are out of order.
        for end in range(len(group) - 1, 0, -1):
            for k in range(end):
                out_of_order = group[k] < group[k + 1] if descending else group[k] > group[k + 1]
                if out_of_order:
                    group[k], group[k + 1] = group[k + 1], group[k]
        result[start::2] = group
    return result
