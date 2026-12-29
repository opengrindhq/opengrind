def num_special_equiv_groups(words: list[str]) -> int:
    firsts = []
    for word in words:
        joined = False
        for first in firsts:
            if can_become(word, first):
                joined = True
                break
        if not joined:
            firsts.append(word)
    return len(firsts)


def can_become(word: str, goal: str) -> bool:
    letters = list(word)
    for i in range(len(letters)):
        j = i
        while j < len(letters) and letters[j] != goal[i]:
            j += 2
        if j >= len(letters):
            return False
        letters[i], letters[j] = letters[j], letters[i]
    return True
