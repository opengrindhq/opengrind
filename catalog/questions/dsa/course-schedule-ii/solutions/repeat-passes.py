def find_order(num_courses, prerequisites):
    taken = set()
    order = []
    while len(order) < num_courses:
        took = []  # what this pass takes
        skipped = []  # what this pass tries and has to leave for the next one
        for c in range(num_courses):
            if c in taken:
                continue
            if all(b in taken for a, b in prerequisites if a == c):
                taken.add(c)
                order.append(c)
                took.append(c)
            else:
                skipped.append(c)
        if not took:
            return []  # a whole pass took nothing, so no later pass can either
    return order
