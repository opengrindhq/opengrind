def find_champion(n: int, edges: list[list[int]]) -> int:
    # For each team, scan the whole edge list to see whether any stronger team is listed against it.
    champions = [team for team in range(n) if all(weaker != team for _, weaker in edges)]
    return champions[0] if len(champions) == 1 else -1
