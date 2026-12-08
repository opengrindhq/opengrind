# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_catalog(rng):
    # Around 500 categories, each with many products at random prices.
    categories = ['cat-' + str(rng.int(0, 499)) for _ in range(N)]
    names = ['item-' + str(i) for i in range(N)]
    prices = [rng.int(0, 10_000) for _ in range(N)]
    return {'categories': categories, 'names': names, 'prices': prices}


def single_category(rng):
    # Every product in one category, so the top price is decided across the whole list.
    names = ['item-' + str(i) for i in range(N)]
    prices = [rng.int(0, 10_000) for _ in range(N)]
    return {'categories': ['only'] * N, 'names': names, 'prices': prices}


def distinct_categories(rng):
    # One product per category, so the output has as many rows as the input.
    categories = ['sku-' + str(i) for i in range(N)]
    names = ['item-' + str(i) for i in range(N)]
    prices = [rng.int(0, 10_000) for _ in range(N)]
    return {'categories': categories, 'names': names, 'prices': prices}
