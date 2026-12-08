def filter_new_contacts(old_names: list[str], old_phones: list[str], new_names: list[str], new_phones: list[str]) -> list[int]:
    # Wrong on purpose: only the name is compared, so a shared phone number is ignored.
    seen = set(old_names)
    return [i for i in range(len(new_names)) if new_names[i] not in seen]
