from collections import defaultdict, deque


def find_all_recipes(recipes, ingredients, supplies):
    missing = {}  # how many items each dish still waits for
    needed_by = defaultdict(list)  # item -> the dishes that list it
    for dish, needs in zip(recipes, ingredients):
        missing[dish] = len(needs)
        for name in needs:
            needed_by[name].append(dish)
    ready = deque(supplies)
    made = []
    while ready:
        item = ready.popleft()
        for dish in needed_by[item]:
            missing[dish] -= 1
            if missing[dish] == 0:  # its last item has arrived
                made.append(dish)
                ready.append(dish)
    return made
