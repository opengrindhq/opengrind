def inverse_weight_sum(nested_list):
    # Wrong on purpose: the deepest level only counts when it holds a whole number.
    found = []
    stack = [(item, 1) for item in nested_list]
    while stack:
        item, depth = stack.pop()
        if item.is_integer():
            found.append((item.get_integer(), depth))
        else:
            stack.extend((sub, depth + 1) for sub in item.get_list())
    if not found:
        return 0
    deepest = max(depth for _, depth in found)
    return sum(value * (deepest - depth + 1) for value, depth in found)
