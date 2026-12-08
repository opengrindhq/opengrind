def depth_weighted_sum(nested_list):
    def deepest(items, depth):
        best = depth
        for item in items:
            if not item.is_integer():
                best = max(best, deepest(item.get_list(), depth + 1))
        return best

    def plain_sum(items):
        total = 0
        for item in items:
            if item.is_integer():
                total += item.get_integer()
            else:
                total += plain_sum(item.get_list())
        return total

    return plain_sum(nested_list) * deepest(nested_list, 1)
