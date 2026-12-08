def fuse_rankings(rankings: list[list[str]], k: int) -> list[str]:
    # Wrong on purpose: the first position is counted as 0, not 1.
    scores: dict[str, float] = {}
    for ranking in rankings:
        for index, doc in enumerate(ranking):
            scores[doc] = scores.get(doc, 0.0) + 1 / (k + index)
    return sorted(scores, key=lambda doc: (-scores[doc], doc))
