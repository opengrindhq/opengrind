def find_content_children(g, s):
    # Wrong on purpose: a cookie must be strictly bigger than the need.
    needs = sorted(g)
    sizes = sorted(s)
    child = 0
    for size in sizes:
        if child < len(needs) and size > needs[child]:
            child += 1
    return child
