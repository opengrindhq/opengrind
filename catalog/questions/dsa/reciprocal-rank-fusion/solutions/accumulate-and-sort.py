def fuse_rankings(rankings: list[list[str]], k: int) -> list[str]:
    scores: dict[str, float] = {}
    for ranking in rankings:
        for rank, doc in enumerate(ranking, start=1):
            weight = 1 / (k + rank)
            before = scores.get(doc, 0.0)
            scores[doc] = before + weight
    ranked = sorted(scores, key=lambda doc: (-scores[doc], doc))
    return ranked
