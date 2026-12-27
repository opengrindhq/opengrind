def rank_documents(documents: list[str], keywords: list[str]) -> list[int]:
    scores = [0] * len(documents)
    for i, doc in enumerate(documents):
        words = doc.split()
        for keyword in keywords:
            found = words.count(keyword)  # reads every word of the document
            scores[i] += found
    order = list(range(len(documents)))
    order.sort(key=lambda d: (-scores[d], d))  # highest score first, lowest index first on ties
    return order
