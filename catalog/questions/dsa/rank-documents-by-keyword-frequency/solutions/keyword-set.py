def rank_documents(documents: list[str], keywords: list[str]) -> list[int]:
    wanted = set(keywords)
    scores = [sum(1 for word in doc.split() if word in wanted) for doc in documents]
    return sorted(range(len(documents)), key=lambda i: (-scores[i], i))
