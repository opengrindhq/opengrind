from collections import Counter


def reorganize_string(s: str) -> str:
    counts = Counter(s)  # how many copies of each letter are left
    out = []
    while len(out) < len(s):
        last = out[-1] if out else ""
        best = ""
        for letter in counts:
            if letter == last or counts[letter] == 0:
                continue
            if best == "" or counts[letter] > counts[best]:
                best = letter
        if best == "":
            return ""  # only copies of the last letter are left
        out.append(best)
        counts[best] -= 1
    return "".join(out)
