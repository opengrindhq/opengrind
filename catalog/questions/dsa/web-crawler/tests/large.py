"""Generators for the large crawls. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _page(host, i):
    return "http://" + host + "/p" + str(i)


def long_chain(rng):
    host = "chain.test"
    parser = {}
    for i in range(999):
        parser[_page(host, i)] = [_page(host, i + 1)]
    parser[_page(host, 999)] = []
    return {"start_url": _page(host, 0), "parser": parser}


def star_pages(rng):
    host = "hub.test"
    center = _page(host, 0)
    leaves = [_page(host, i) for i in range(1, 1000)]
    parser = {center: leaves}
    for i, leaf in enumerate(leaves):
        parser[leaf] = ["http://far.test/x" + str(i)] if i % 3 == 0 else []
    return {"start_url": center, "parser": parser}


def random_pages(rng):
    host = "web.test"
    count = 800
    parser = {}
    for i in range(count):
        links = []
        for _ in range(rng.int(0, 5)):
            if rng.int(1, 5) == 1:
                links.append("http://far.test/x" + str(rng.int(0, 99)))
            else:
                links.append(_page(host, rng.int(0, count - 1)))
        parser[_page(host, i)] = links
    return {"start_url": _page(host, 0), "parser": parser}


def random_small_pages(rng):
    hosts = ["one.test", "two.test", "three.test"]
    pages = [_page(hosts[i % 3], i) for i in range(40)]
    parser = {}
    for page in pages:
        parser[page] = [pages[rng.int(0, 39)] for _ in range(rng.int(0, 3))]
    return {"start_url": pages[0], "parser": parser}
