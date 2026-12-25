def get_happy_string(n: int, k: int) -> str:
    found = []  # every valid string, in alphabetical order

    def extend(text: str) -> None:
        if len(text) == n:
            found.append(text)
            return
        for letter in "abc":
            if not text or text[-1] != letter:  # never the same letter twice in a row
                extend(text + letter)

    extend("")
    return found[k - 1] if k <= len(found) else ""
