def shortest_word_distance(words: list[str], word1: str, word2: str) -> int:
    places1 = [i for i, word in enumerate(words) if word == word1]
    places2 = [i for i, word in enumerate(words) if word == word2]
    best = len(words)
    for place1 in places1:
        for place2 in places2:
            if place1 != place2:
                gap = abs(place1 - place2)
                best = min(best, gap)
    return best
