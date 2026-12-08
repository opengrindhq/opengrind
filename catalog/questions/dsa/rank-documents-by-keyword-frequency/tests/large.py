# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def _word(rng):
    n = rng.int(1, 6)
    return "".join(chr(rng.int(97, 122)) for _ in range(n))


def _keywords(rng):
    keywords = []
    seen = set()
    while len(keywords) < 1000:
        w = _word(rng)
        if w not in seen:
            seen.add(w)
            keywords.append(w)
    return keywords


def random_docs(rng):
    keywords = _keywords(rng)
    documents = []
    for _ in range(10000):
        words = []
        for _ in range(rng.int(0, 20)):
            if rng.int(0, 1) == 0:
                words.append(_word(rng))
            else:
                words.append(keywords[rng.int(0, 999)])
        documents.append(" ".join(words))
    return {"documents": documents, "keywords": keywords}


def long_docs(rng):
    keywords = _keywords(rng)
    documents = []
    for _ in range(100):
        words = []
        for _ in range(2000):
            if rng.int(0, 1) == 0:
                words.append(_word(rng))
            else:
                words.append(keywords[rng.int(0, 999)])
        documents.append(" ".join(words))
    return {"documents": documents, "keywords": keywords}


def same_docs(rng):
    keywords = _keywords(rng)
    doc = " ".join([keywords[0]] * 20)
    return {"documents": [doc] * 10000, "keywords": keywords}
