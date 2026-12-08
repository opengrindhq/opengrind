def depth_weighted_sum(nested_list):
    def walk(items, depth):
        total = 0
        for item in items:
            if item.is_integer():
                total += item.get_integer() * depth
            else:
                total += walk(item.get_list(), depth + 1)
        return total

    return walk(nested_list, 1)
