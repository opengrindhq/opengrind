def distinct_subsequences_sorted(s: str) -> list[str]:
    results = []
    n = len(s)

    def build(start, chosen):
        results.append(chosen)
        tried = set()
        for i in range(start, n):
            if s[i] in tried:
                continue
            tried.add(s[i])
            build(i + 1, chosen + s[i])

    build(0, '')
    results.sort()
    return results
