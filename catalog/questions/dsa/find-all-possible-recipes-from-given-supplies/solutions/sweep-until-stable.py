def find_all_recipes(recipes, ingredients, supplies):
    needs = dict(zip(recipes, ingredients))
    have = set(supplies)
    made = []
    todo = recipes
    changed = True
    while changed:
        took = []  # what this sweep makes
        skipped = []  # what this sweep checks and has to leave for the next one
        for dish in todo:
            if all(item in have for item in needs[dish]):
                have.add(dish)
                made.append(dish)
                took.append(dish)
            else:
                skipped.append(dish)
        todo = skipped
        changed = len(took) > 0  # a sweep that makes nothing means no later sweep can either
    return made
