def shortest_distance(words: list[str], word1: str, word2: str) -> int:
    places1 = [i for i, word in enumerate(words) if word == word1]
    places2 = [i for i, word in enumerate(words) if word == word2]
    best = len(words)
    for place1 in places1:
        for place2 in places2:
            first, second = min(place1, place2), max(place1, place2)
            gap = second - first
            best = min(best, gap)
    return best
