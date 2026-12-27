def bpe_encode(text: str, threshold: int) -> list[int]:
    chars = sorted(set(text))
    ids = {c: i for i, c in enumerate(chars)}
    tokens = [ids[c] for c in text]
    largest_id = len(chars) - 1
    while True:
        counts = {}
        first = {}
        for start in range(len(tokens) - 1):
            pair = (tokens[start], tokens[start + 1])
            counts[pair] = counts.get(pair, 0) + 1
            first.setdefault(pair, start)
        if not counts:
            break
        best = max(counts.values())
        if best < threshold:
            break
        best_pair = min((p for p in counts if counts[p] == best), key=lambda p: first[p])
        largest_id += 1
        merged = []
        i = 0
        while i < len(tokens):
            if i + 1 < len(tokens) and (tokens[i], tokens[i + 1]) == best_pair:
                merged.append(largest_id)
                i += 2
            else:
                merged.append(tokens[i])
                i += 1
        tokens = merged
    return tokens
