def fuse_rankings(rankings: list[list[str]], k: int) -> list[str]:
    docs = list(dict.fromkeys(doc for ranking in rankings for doc in ranking))
    scores: dict[str, float] = {}
    for doc in docs:
        total = 0.0
        for ranking in rankings:
            weight = 0.0  # a document missing from this list adds nothing
            if doc in ranking:
                rank = ranking.index(doc) + 1
                weight = 1 / (k + rank)
            total += weight
        scores[doc] = total
    ranked = sorted(docs, key=lambda doc: (-scores[doc], doc))
    return ranked
