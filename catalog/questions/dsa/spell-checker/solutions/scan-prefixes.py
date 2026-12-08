def spell_checker(dictionary: list[str], query: str) -> list[str]:
    if query in dictionary:
        return []
    for length in range(len(query), 0, -1):
        prefix = query[:length]
        found = [word for word in dictionary if word.startswith(prefix)]
        if found:
            return found
    return []
