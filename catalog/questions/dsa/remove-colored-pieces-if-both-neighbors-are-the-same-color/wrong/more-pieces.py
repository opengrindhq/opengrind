def winner_of_game(colors: str) -> bool:
    # Wrong on purpose: compares how many pieces each colour has.
    return colors.count("A") > colors.count("B")
