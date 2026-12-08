def get_folder_names(names: list[str]) -> list[str]:
    taken = set()
    result = []
    for name in names:
        if name not in taken:
            taken.add(name)
            result.append(name)
            continue
        k = 1
        while f"{name}({k})" in taken:
            k += 1
        taken.add(f"{name}({k})")
        result.append(f"{name}({k})")
    return result
