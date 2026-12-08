def query_results(limit, queries):
    color_of = {}
    result = []
    for ball, color in queries:
        color_of[ball] = color
        # Look at every painted ball again after each query.
        result.append(len(set(color_of.values())))
    return result
