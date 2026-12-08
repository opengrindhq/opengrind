N_MOVIES = 10000


def random_cast(rng):
    pool = ['actor' + str(i) for i in range(20000)]
    movies = [rng.sample(pool, 10) for _ in range(N_MOVIES)]
    return {'movies': movies, 'a': 'actor0', 'b': 'actor19999'}


def chain_row(rng):
    movies = [['c' + str(i), 'c' + str(i + 1)] for i in range(N_MOVIES)]
    rng.shuffle(movies)
    return {'movies': movies, 'a': 'c0', 'b': 'c10000'}


def dense_block(rng):
    pool = ['member' + str(i) for i in range(3000)]
    movies = [rng.sample(pool, 100) for _ in range(1000)]
    return {'movies': movies, 'a': 'member0', 'b': 'member2999'}
