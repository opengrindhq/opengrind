def get_folder_names(names: list[str]) -> list[str]:
    taken = set()
    next_k = {}  # the next suffix to try for each base name
    result = []
    for name in names:
        if name not in taken:
            taken.add(name)
            result.append(name)
            continue
        # A suffix that is taken stays taken, so the search can resume where it stopped.
        start = next_k.get(name, 1)
        k = start
        while f"{name}({k})" in taken:
            k += 1
        new_name = f"{name}({k})"
        next_k[name] = k + 1
        taken.add(new_name)
        result.append(new_name)
    return result
