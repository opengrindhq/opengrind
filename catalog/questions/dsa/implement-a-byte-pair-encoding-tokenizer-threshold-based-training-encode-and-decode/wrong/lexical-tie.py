def bpe_encode(text: str, threshold: int) -> list[int]:
    # Wrong on purpose: ties go to the alphabetically first pair, not the one seen first.
    strs = sorted(set(text))
    ids = {c: i for i, c in enumerate(strs)}
    tokens = [ids[c] for c in text]
    while True:
        counts = {}
        for i in range(len(tokens) - 1):
            pair = (tokens[i], tokens[i + 1])
            counts[pair] = counts.get(pair, 0) + 1
        if not counts:
            break
        best = max(counts.values())
        if best < threshold:
            break
        a, b = min((p for p in counts if counts[p] == best), key=lambda p: (strs[p[0]], strs[p[1]]))
        merged = []
        i = 0
        while i < len(tokens):
            if i + 1 < len(tokens) and tokens[i] == a and tokens[i + 1] == b:
                merged.append(len(strs))
                i += 2
            else:
                merged.append(tokens[i])
                i += 1
        strs.append(strs[a] + strs[b])
        tokens = merged
    return tokens
