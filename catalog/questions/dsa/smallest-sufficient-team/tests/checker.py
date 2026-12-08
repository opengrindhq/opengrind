def check(args, expected, actual):
    """Many teams are the smallest. The answer must be a list of distinct valid indices, as small as the
    expected team, that together know every required skill."""
    req, people = args["req_skills"], args["people"]
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    if len(set(actual)) != len(actual):
        return False
    known = set()
    for i in actual:
        if not isinstance(i, int) or not 0 <= i < len(people):
            return False
        known.update(people[i])
    return set(req) <= known
