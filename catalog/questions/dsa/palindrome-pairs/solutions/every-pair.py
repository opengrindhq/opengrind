def palindrome_pairs(words):
    out = []
    for i, a in enumerate(words):
        for j, b in enumerate(words):
            if i != j:
                joined = a + b
                if joined == joined[::-1]:
                    out.append([i, j])
    return out
