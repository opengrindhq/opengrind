def rank_documents(documents: list[str], keywords: list[str]) -> list[int]:
    scores = []
    for doc in documents:
        words = doc.split()
        scores.append(sum(words.count(k) for k in keywords))
    return sorted(range(len(documents)), key=lambda i: (-scores[i], i))
