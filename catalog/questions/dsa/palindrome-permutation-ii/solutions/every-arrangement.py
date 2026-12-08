def generate_palindromes(s):
    found = set()

    def walk(rest, chosen):
        if not rest:
            if chosen == chosen[::-1]:
                found.add(chosen)
            return
        for i, ch in enumerate(rest):
            walk(rest[:i] + rest[i + 1:], chosen + ch)

    walk(s, "")
    return sorted(found)
