def inverse_weight_sum(nested_list):
    unweighted = 0  # sum of the integers seen so far, from the top down to this depth
    total = 0
    level = list(nested_list)
    while level:
        below = []
        for item in level:
            if item.is_integer():
                unweighted += item.get_integer()
            else:
                below.extend(item.get_list())
        total += unweighted
        level = below
    return total
