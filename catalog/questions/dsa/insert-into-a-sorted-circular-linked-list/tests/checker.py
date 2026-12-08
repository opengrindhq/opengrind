def check(args, expected, actual):
    """Any sorted circle that holds the old values and the new one is right, if it reads from the same starting node."""
    circle, value = args["circle"], args["insert_val"]
    if sorted(actual) != sorted(circle + [value]):
        return False
    if not circle:
        return len(actual) == 1
    if actual[0] != circle[0]:
        return False
    n = len(actual)
    drops = sum(1 for i in range(n) if actual[i] > actual[(i + 1) % n])
    return drops <= 1
