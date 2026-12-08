"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz0123456789"


def long_url_at_limit(rng):
    path = "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(10_000 - 18))
    url = "https://long.test/" + path
    return {"calls": ["Codec", "encode", "decode"], "inputs": [[], [url], [{"from": 1}]]}


def many_urls(rng):
    urls = []
    for _ in range(400):
        slug = "".join(LETTERS[rng.int(0, 25)] for _ in range(12))
        urls.append("https://site.test/p/" + slug)
    calls, inputs = ["Codec"], [[]]
    for url in urls:
        calls.append("encode")
        inputs.append([url])
    order = list(range(400))
    rng.shuffle(order)
    for i in order:
        calls.append("decode")
        inputs.append([{"from": i + 1}])
    return {"calls": calls, "inputs": inputs}
