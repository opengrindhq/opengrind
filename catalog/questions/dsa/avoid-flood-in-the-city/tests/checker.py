def check(args, expected, actual):
    rains = args["rains"]
    if expected == []:
        # Impossible inputs have exactly one answer: the empty list.
        return actual == []
    if not isinstance(actual, list) or len(actual) != len(rains):
        return False
    full = set()
    for lake, dried in zip(rains, actual):
        if lake > 0:
            if dried != -1 or lake in full:
                return False
            full.add(lake)
        else:
            if not isinstance(dried, int) or isinstance(dried, bool) or dried < 1:
                return False
            full.discard(dried)
    return True
