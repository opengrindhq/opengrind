def find_all_recipes(recipes, ingredients, supplies):
    # Wrong on purpose: one pass in the order listed, so a recipe that needs a later one is judged too early.
    have = set(supplies)
    made = []
    for name, needs in zip(recipes, ingredients):
        if all(item in have for item in needs):
            have.add(name)
            made.append(name)
    return made
