def deck_revealed_increasing(deck: list[int]) -> list[int]:
    # Wrong on purpose: sorts the cards and stops there, without working out where the reveal order puts them.
    return sorted(deck)
