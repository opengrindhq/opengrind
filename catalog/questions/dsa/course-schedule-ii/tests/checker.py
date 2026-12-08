def check(args, expected, actual):
    # The reference found a loop: the only correct answer is an empty list.
    if expected == []:
        return actual == []
    # Any order is fine, as long as each course appears once and comes after its prerequisites.
    n = args["num_courses"]
    if sorted(actual) != list(range(n)):
        return False
    position = {course: i for i, course in enumerate(actual)}
    return all(position[b] < position[a] for a, b in args["prerequisites"])
