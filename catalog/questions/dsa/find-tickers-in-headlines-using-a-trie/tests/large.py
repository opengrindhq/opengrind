# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
LETTERS = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz'
UPPER = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'


def random_names(rng):
    n = 10_000
    companies = [''.join(LETTERS[rng.int(0, 51)] for _ in range(rng.int(3, 20))) for _ in range(n)]
    tickers = [''.join(UPPER[rng.int(0, 25)] for _ in range(rng.int(2, 5))) for _ in range(n)]
    headline = ''.join(' ' if rng.int(0, 5) == 0 else LETTERS[rng.int(0, 51)] for _ in range(100_000))
    return {'companies': companies, 'tickers': tickers, 'headline': headline}


def dense_binary(rng):
    # Short names over two letters, so most names occur many times in the headline.
    n = 10_000
    companies = [''.join('AB'[rng.int(0, 1)] for _ in range(rng.int(6, 12))) for _ in range(n)]
    tickers = [''.join(UPPER[rng.int(0, 25)] for _ in range(3)) for _ in range(n)]
    headline = ''.join(' ' if rng.int(0, 3) == 0 else 'AB'[rng.int(0, 1)] for _ in range(100_000))
    return {'companies': companies, 'tickers': tickers, 'headline': headline}


def all_a_names(rng):
    # Names are runs of A of every length from 1 to 20, repeated, each with its own ticker.
    n = 10_000
    companies = ['A' * (1 + i % 20) for i in range(n)]
    tickers = [UPPER[i // 676 % 26] + UPPER[i // 26 % 26] + UPPER[i % 26] for i in range(n)]
    return {'companies': companies, 'tickers': tickers, 'headline': 'A' * 100_000}
