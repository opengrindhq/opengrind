def find_order(num_courses, prerequisites):
    taken = set()
    order = []
    while len(taken) < num_courses:
        progress = False
        for c in range(num_courses):
            if c not in taken and all(b in taken for a, b in prerequisites if a == c):
                taken.add(c)
                order.append(c)
                progress = True
        if not progress:
            return []
    return order
