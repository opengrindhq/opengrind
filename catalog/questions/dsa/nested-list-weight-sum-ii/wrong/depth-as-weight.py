def inverse_weight_sum(nested_list):
    # Wrong on purpose: weighs each number by its depth from the top, which is the other weight sum.
    total = 0
    stack = [(item, 1) for item in nested_list]
    while stack:
        item, depth = stack.pop()
        if item.is_integer():
            total += item.get_integer() * depth
        else:
            stack.extend((sub, depth + 1) for sub in item.get_list())
    return total
