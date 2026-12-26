def spell_checker(dictionary: list[str], query: str) -> list[str]:
    if query in dictionary:
        return []
    for length in range(len(query), 0, -1):
        prefix = query[:length]
        found = []
        for word in dictionary:
            matches = word.startswith(prefix)
            if matches:
                found.append(word)
        if found:
            return found
    return []
