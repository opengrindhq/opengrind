def get_happy_string(n: int, k: int) -> str:
    found = []

    def extend(text: str) -> None:
        if len(text) == n:
            found.append(text)
            return
        for letter in "abc":
            if not text or text[-1] != letter:
                extend(text + letter)

    extend("")
    return found[k - 1] if k <= len(found) else ""
