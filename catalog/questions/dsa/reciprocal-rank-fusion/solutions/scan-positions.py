def fuse_rankings(rankings: list[list[str]], k: int) -> list[str]:
    docs = set()
    for ranking in rankings:
        docs.update(ranking)
    scores = {}
    for doc in docs:
        total = 0.0
        for ranking in rankings:
            if doc in ranking:
                total += 1 / (k + ranking.index(doc) + 1)
        scores[doc] = total
    return sorted(docs, key=lambda doc: (-scores[doc], doc))
