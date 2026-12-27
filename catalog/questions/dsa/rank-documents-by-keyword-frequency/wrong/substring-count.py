def rank_documents(documents: list[str], keywords: list[str]) -> list[int]:
    # Wrong on purpose: counts keyword text anywhere in a document, even inside longer words.
    scores = [0] * len(documents)
    for i, doc in enumerate(documents):
        for keyword in keywords:
            found = doc.count(keyword)
            scores[i] += found
    order = list(range(len(documents)))
    order.sort(key=lambda d: (-scores[d], d))
    return order
