def query_results(limit, queries):
    color_of = {}  # ball -> the color it wears now
    result = []
    for ball, color in queries:
        color_of[ball] = color
        # Read every painted ball again after each query.
        distinct = set(color_of.values())
        result.append(len(distinct))
    return result
