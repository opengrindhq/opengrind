def filter_new_contacts(old_names: list[str], old_phones: list[str], new_names: list[str], new_phones: list[str]) -> list[int]:
    seen_names = set()
    seen_phones = set()
    for j in range(len(old_names)):
        seen_names.add(old_names[j])
        seen_phones.add(old_phones[j])
    keep = []
    for i in range(len(new_names)):
        name_seen = new_names[i] in seen_names
        phone_seen = new_phones[i] in seen_phones
        if not name_seen and not phone_seen:
            keep.append(i)
    return keep
