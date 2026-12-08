def distinct_subsequences_sorted(s: str) -> list[str]:
    # Wrong on purpose: a letter is skipped only when it equals the one just before it.
    results = []
    n = len(s)

    def build(start, chosen):
        results.append(chosen)
        for i in range(start, n):
            if i > start and s[i] == s[i - 1]:
                continue
            build(i + 1, chosen + s[i])

    build(0, '')
    results.sort()
    return results
