def word_break(s: str, word_dict: list[str]) -> list[str]:
    words = set(word_dict)
    memo = {}

    # Every way to cut the letters from start to the end, each as a list of pieces.
    def ways_from(start):
        if start == len(s):
            return [[]]  # nothing left: one way, with no pieces
        if start not in memo:
            found = []
            for end in range(start + 1, len(s) + 1):
                piece = s[start:end]
                if piece in words:
                    rests = ways_from(end)
                    joined = [[piece] + rest for rest in rests]
                    found += joined
            memo[start] = found
        return memo[start]

    sentences = [" ".join(pieces) for pieces in ways_from(0)]
    return sentences
