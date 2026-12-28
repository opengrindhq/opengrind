def synonymous_sentences(pairs: list[str], sentence: list[str]) -> list[str]:
    # Wrong on purpose: a sentence is kept once per way it is built, so a synonym listed twice repeats it.
    syn: dict[str, list[str]] = {}
    for i in range(0, len(pairs), 2):
        a, b = pairs[i], pairs[i + 1]
        syn.setdefault(a, []).append(b)
        syn.setdefault(b, []).append(a)

    partial = [""]
    for w in sentence:
        options = [w] + syn.get(w, [])
        grown = []
        for prefix in partial:
            for opt in options:
                grown.append(opt if prefix == "" else prefix + " " + opt)
        partial = grown

    return sorted(partial)
