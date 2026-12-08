def filter_new_contacts(old_names: list[str], old_phones: list[str], new_names: list[str], new_phones: list[str]) -> list[int]:
    seen_names = set(old_names)
    seen_phones = set(old_phones)
    return [i for i in range(len(new_names)) if new_names[i] not in seen_names and new_phones[i] not in seen_phones]
