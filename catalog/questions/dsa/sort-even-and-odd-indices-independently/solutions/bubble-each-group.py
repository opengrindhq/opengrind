def sort_even_odd(nums: list[int]) -> list[int]:
    result = list(nums)
    for start, descending in ((0, False), (1, True)):
        group = result[start::2]
        # Bubble sort the group: swap neighbours that are out of order.
        for end in range(len(group) - 1, 0, -1):
            for k in range(end):
                left, right = group[k], group[k + 1]
                out_of_order = left < right if descending else left > right
                if out_of_order:
                    group[k], group[k + 1] = right, left
        result[start::2] = group
    return result
