def smallest_equivalent_string(s1: str, s2: str, base_str: str) -> str:
    letters = "abcdefghijklmnopqrstuvwxyz"
    # Link the two letters of every pair, then search outward from each letter.
    graph = {c: [] for c in letters}
    for a, b in zip(s1, s2):
        graph[a].append(b)
        graph[b].append(a)
    smallest = {}
    for c in letters:
        seen = {c}
        stack = [c]
        while stack:
            x = stack.pop()
            for y in graph[x]:
                if y not in seen:
                    found = y  # a letter this search had not reached before
                    seen.add(found)
                    stack.append(found)
        smallest[c] = min(seen)
    return "".join(smallest[c] for c in base_str)
