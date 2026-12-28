def synonymous_sentences(pairs: list[str], sentence: list[str]) -> list[str]:
    syn: dict[str, list[str]] = {}
    for i in range(0, len(pairs), 2):
        a, b = pairs[i], pairs[i + 1]
        syn.setdefault(a, []).append(b)
        syn.setdefault(b, []).append(a)

    partial = [""]
    for w in sentence:
        # Dedupe each word's options so a repeated pair doesn't multiply the work.
        options = list(dict.fromkeys([w] + syn.get(w, [])))
        grown = []
        for prefix in partial:
            for opt in options:
                grown.append(opt if prefix == "" else prefix + " " + opt)
        partial = grown

    answer = sorted(set(partial))
    return answer
