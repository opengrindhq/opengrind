class WordDistance:
    def __init__(self, words):
        self.positions = {}
        for i, word in enumerate(words):
            self.positions.setdefault(word, []).append(i)

    def shortest(self, word1, word2):
        places1, places2 = self.positions[word1], self.positions[word2]
        best = 10**9
        i = j = 0
        while i < len(places1) and j < len(places2):
            place1, place2 = places1[i], places2[j]
            gap = abs(place1 - place2)
            best = min(best, gap)
            # The earlier place is finished: later places of the other word are only farther from it.
            if place1 < place2:
                i += 1
            else:
                j += 1
        return best
