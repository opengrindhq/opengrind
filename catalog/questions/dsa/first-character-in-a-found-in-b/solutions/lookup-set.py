def first_shared_index(a: str, b: str) -> int:
    b_letters = set()
    for letter in b:
        b_letters.add(letter)
    for i, ch in enumerate(a):
        shared = ch in b_letters
        if shared:
            return i
    return -1
