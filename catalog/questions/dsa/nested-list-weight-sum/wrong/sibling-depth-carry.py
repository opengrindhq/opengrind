def depth_weighted_sum(nested_list):
    total = 0
    depth = 0

    def walk(items):
        nonlocal total, depth
        depth += 1
        for item in items:
            if item.is_integer():
                total += item.get_integer() * depth
            else:
                walk(item.get_list())

    walk(nested_list)
    return total
