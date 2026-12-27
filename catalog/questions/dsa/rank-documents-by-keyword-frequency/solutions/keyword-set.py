def rank_documents(documents: list[str], keywords: list[str]) -> list[int]:
    wanted = set(keywords)
    scores = [0] * len(documents)
    for i, doc in enumerate(documents):
        words = doc.split()
        for word in words:
            if word in wanted:
                scores[i] += 1
    order = list(range(len(documents)))
    order.sort(key=lambda d: (-scores[d], d))  # highest score first, lowest index first on ties
    return order
