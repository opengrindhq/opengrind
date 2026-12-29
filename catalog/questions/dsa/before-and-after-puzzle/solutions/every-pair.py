def before_and_after(phrases: list[str]) -> list[str]:
    n = len(phrases)
    words = [p.split() for p in phrases]
    merged = set()
    for i in range(n):
        last = words[i][-1]
        for j in range(n):
            if j != i and words[j][0] == last:
                merged.add(" ".join(words[i] + words[j][1:]))
    return sorted(merged)
