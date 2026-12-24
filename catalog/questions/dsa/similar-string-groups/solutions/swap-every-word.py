def num_similar_groups(strs: list[str]) -> int:
    # From each unvisited word, walk to every word one swap away that is in the list, and mark them all.
    words = set(strs)
    seen: set[str] = set()
    groups = 0
    for start in strs:
        if start in seen:
            continue
        groups += 1
        seen.add(start)
        stack = [start]
        while stack:
            word = stack.pop()
            found = []  # the new friends this word leads to
            letters = list(word)
            for i in range(len(letters)):
                for j in range(i + 1, len(letters)):
                    letters[i], letters[j] = letters[j], letters[i]
                    other = "".join(letters)
                    if other in words and other not in seen:
                        seen.add(other)
                        found.append(other)
                    letters[i], letters[j] = letters[j], letters[i]
            stack.extend(found)
    return groups
