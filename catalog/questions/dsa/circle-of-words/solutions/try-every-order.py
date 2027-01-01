def can_form_circle(words: list[str]) -> bool:
    used = [False] * len(words)

    def extend(word: str, placed: int) -> bool:
        last = word[-1]
        if placed == len(words):
            return last == words[0][0]  # the line must join back to its start
        for i, following in enumerate(words):
            if not used[i] and following[0] == last:
                used[i] = True
                if extend(following, placed + 1):
                    return True
                used[i] = False
        return False

    used[0] = True
    return extend(words[0], 1)
