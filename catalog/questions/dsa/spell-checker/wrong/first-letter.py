def spell_checker(dictionary: list[str], query: str) -> list[str]:
    # Wrong on purpose: suggest every word that shares only the first letter.
    if query in dictionary:
        return []
    return [word for word in dictionary if word[:1] == query[:1]]
