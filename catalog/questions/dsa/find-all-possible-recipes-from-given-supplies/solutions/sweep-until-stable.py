def find_all_recipes(recipes, ingredients, supplies):
    # Sweep the unmade recipes again and again, making every one whose items are all in hand,
    # until a whole sweep makes nothing new.
    have = set(supplies)
    made = []
    todo = list(zip(recipes, ingredients))
    changed = True
    while changed:
        changed = False
        rest = []
        for name, needs in todo:
            if all(item in have for item in needs):
                have.add(name)
                made.append(name)
                changed = True
            else:
                rest.append((name, needs))
        todo = rest
    return made
