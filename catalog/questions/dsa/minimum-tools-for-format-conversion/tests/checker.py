def check(args, expected, actual):
    # A valid answer is a chain of tools that reaches the target, and it must be as short as the expected one.
    tools = args['tools']
    source = args['source']
    target = args['target']
    if not isinstance(actual, list):
        return False
    if any(not isinstance(i, int) or i < 0 or i >= len(tools) for i in actual):
        return False
    if len(actual) != len(expected):
        return False
    reach = {source}
    for i in actual:
        tool = set(tools[i])
        if not (reach & tool):
            return False
        reach = tool
    return target in reach
