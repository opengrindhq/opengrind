def smallest_equivalent_string(s1, s2, base_str):
    letters = "abcdefghijklmnopqrstuvwxyz"
    # Link the two letters of every pair, then search outward from each letter.
    graph = {c: set() for c in letters}
    for a, b in zip(s1, s2):
        graph[a].add(b)
        graph[b].add(a)
    smallest = {}
    for c in letters:
        seen = {c}
        stack = [c]
        while stack:
            x = stack.pop()
            for y in graph[x]:
                if y not in seen:
                    seen.add(y)
                    stack.append(y)
        smallest[c] = min(seen)
    return "".join(smallest[c] for c in base_str)
