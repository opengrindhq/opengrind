def expressive_words(s: str, words: list[str]) -> int:
    def split(text: str) -> list[tuple[str, int]]:
        out = []
        for ch in text:
            if out and out[-1][0] == ch:
                out[-1] = (ch, out[-1][1] + 1)
            else:
                out.append((ch, 1))
        return out

    def reach(built: str, i: int) -> bool:
        # built holds the runs before run i, each at the size chosen for it.
        if i == len(runs):
            return built == s
        letter, length = runs[i]
        room = len(s) - len(built)
        for size in range(length, room + 1):
            # A run keeps its size, or grows to three letters or more.
            if size == length or size >= 3:
                if reach(built + letter * size, i + 1):
                    return True
        return False

    count = 0
    for word in words:
        runs = split(word)
        if reach("", 0):
            count += 1
    return count
