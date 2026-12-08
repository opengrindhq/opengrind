from collections import defaultdict, deque


def find_all_recipes(recipes, ingredients, supplies):
    # Each recipe counts the items it still lacks. Popping an item lowers the count of every recipe
    # that needs it; a recipe whose count reaches zero is made and joins the queue.
    missing = {}
    needed_by = defaultdict(list)
    for name, needs in zip(recipes, ingredients):
        missing[name] = len(needs)
        for item in needs:
            needed_by[item].append(name)
    ready = deque(supplies)
    made = []
    while ready:
        item = ready.popleft()
        for dish in needed_by[item]:
            missing[dish] -= 1
            if missing[dish] == 0:
                made.append(dish)
                ready.append(dish)
    return made
