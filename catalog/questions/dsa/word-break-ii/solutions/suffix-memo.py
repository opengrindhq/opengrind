def word_break(s: str, word_dict: list[str]) -> list[str]:
    words = set(word_dict)
    memo = {}

    def sentences_from(start):
        # Every way to cut the rest of s from this position, each as a list of pieces.
        if start == len(s):
            return [[]]
        if start not in memo:
            found = []
            for end in range(start + 1, len(s) + 1):
                piece = s[start:end]
                if piece in words:
                    for rest in sentences_from(end):
                        found.append([piece] + rest)
            memo[start] = found
        return memo[start]

    return [" ".join(pieces) for pieces in sentences_from(0)]
