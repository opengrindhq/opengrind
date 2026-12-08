def find_all_concatenated_words_in_a_dict(words):
    pool = set(words)

    def can_build(rest, whole):
        if rest == "":
            return True
        for end in range(1, len(rest) + 1):
            piece = rest[:end]
            if piece != whole and piece in pool and can_build(rest[end:], whole):
                return True
        return False

    return [w for w in words if can_build(w, w)]
