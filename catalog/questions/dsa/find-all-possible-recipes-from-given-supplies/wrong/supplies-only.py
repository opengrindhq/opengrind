def find_all_recipes(recipes, ingredients, supplies):
    # Wrong on purpose: only the pantry counts, so a recipe used as an item is never available.
    have = set(supplies)
    return [name for name, needs in zip(recipes, ingredients) if all(item in have for item in needs)]
