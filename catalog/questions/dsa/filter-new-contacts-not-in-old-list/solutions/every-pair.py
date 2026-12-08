def filter_new_contacts(old_names: list[str], old_phones: list[str], new_names: list[str], new_phones: list[str]) -> list[int]:
    keep = []
    for i in range(len(new_names)):
        clash = False
        for j in range(len(old_names)):
            if new_names[i] == old_names[j] or new_phones[i] == old_phones[j]:
                clash = True
                break
        if not clash:
            keep.append(i)
    return keep
