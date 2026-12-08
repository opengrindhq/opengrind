"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def unique_words(rng, count, length):
    seen = set()
    words = []
    while len(words) < count:
        w = "".join(LETTERS[rng.int(0, 25)] for _ in range(length))
        if w not in seen:
            seen.add(w)
            words.append(w)
    return words


def long_chain(rng):
    # 100 recipes in one chain: the first needs a pantry item, each later one needs the recipe before it.
    # The list is shuffled, so the chain has to be followed rather than read in order.
    names = unique_words(rng, 101, 6)
    dishes, start = names[:100], names[100]
    needs = [[start]] + [[dishes[i - 1]] for i in range(1, 100)]
    order = list(range(100))
    rng.shuffle(order)
    return {
        "recipes": [dishes[i] for i in order],
        "ingredients": [needs[i] for i in order],
        "supplies": [start],
    }


def all_supplied(rng):
    # 100 pantry items and 100 recipes, each recipe needing every pantry item in its own order.
    names = unique_words(rng, 200, 10)
    dishes, pantry = names[:100], names[100:]
    needs = []
    for _ in dishes:
        items = list(pantry)
        rng.shuffle(items)
        needs.append(items)
    return {"recipes": dishes, "ingredients": needs, "supplies": pantry}


def random_kitchen(rng):
    # 100 recipes and 100 pantry items. Each recipe needs 1 to 4 items drawn from all the other names,
    # and 60 of the pantry items are in stock, so many recipes depend on each other or stay out of reach.
    names = unique_words(rng, 200, 5)
    dishes, pantry = names[:100], names[100:]
    everything = names
    needs = []
    for dish in dishes:
        pool = [x for x in everything if x != dish]
        needs.append(rng.sample(pool, rng.int(1, 4)))
    return {"recipes": dishes, "ingredients": needs, "supplies": rng.sample(pantry, 60)}
