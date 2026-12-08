def check(args, expected, actual):
    # Two sums can be equally close to the target, one on each side. Either one is right.
    return abs(actual - args["target"]) == abs(expected - args["target"])
