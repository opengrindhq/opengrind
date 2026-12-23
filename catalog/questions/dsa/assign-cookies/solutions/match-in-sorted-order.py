def find_content_children(g, s):
    needs = sorted(g)
    sizes = sorted(s)
    child = 0
    for size in sizes:
        if child < len(needs):
            need = needs[child]
            # A cookie too small for the least demanding waiting child is too small for everyone waiting.
            if size >= need:
                child += 1
    return child
