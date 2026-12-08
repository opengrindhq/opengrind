def rank_documents(documents: list[str], keywords: list[str]) -> list[int]:
    # Wrong on purpose: counts keyword text anywhere in a document, even inside longer words.
    scores = [sum(doc.count(k) for k in keywords) for doc in documents]
    return sorted(range(len(documents)), key=lambda i: (-scores[i], i))
