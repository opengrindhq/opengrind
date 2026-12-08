N = 100_000


def many_companies(rng):
    # 1000 companies of 100 products each: 100,000 products in all.
    return {"companies": [[rng.int(0, 10_000) for _ in range(100)] for _ in range(1000)]}


def one_long_company(rng):
    # One company holding every product: the total limit in a single list.
    return {"companies": [[rng.int(0, 10_000) for _ in range(N)]]}


def ragged_companies(rng):
    # Uneven sizes, from empty to 100 products, all within the total limit.
    companies = []
    for _ in range(1000):
        size = rng.int(0, 100)
        companies.append([rng.int(0, 10_000) for _ in range(size)])
    return {"companies": companies}
