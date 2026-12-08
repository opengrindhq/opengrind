def top_rated_title(titles: list[str], ratings: list[int]) -> str:
    best_title = titles[0]
    best_rating = ratings[0]
    for i in range(1, len(titles)):
        if ratings[i] > best_rating or (ratings[i] == best_rating and titles[i] < best_title):
            best_title = titles[i]
            best_rating = ratings[i]
    return best_title
