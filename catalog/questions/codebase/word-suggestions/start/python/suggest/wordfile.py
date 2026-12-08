"""The nightly word file: every word and its count, so a restarted service starts where it left off.

One word per line, its count first and a tab between them. Lines that start with # are notes, and
blank lines are skipped.

    # words 2
    30\trainbow
    12\train
"""
from . import words


class WordFileError(ValueError):
    def __init__(self, line, reason):
        super().__init__(f"line {line}: {reason}")
        self.line = line
        self.reason = reason


def read(text):
    """The (word, count) pairs in a word file, in file order. Raises WordFileError on a damaged line."""
    pairs = []
    seen = set()
    for number, line in enumerate(text.split("\n"), start=1):
        line = line.rstrip("\r")
        if not line or line.startswith("#"):
            continue
        count_text, tab, word_text = line.partition("\t")
        if not tab:
            raise WordFileError(number, "no tab between the count and the word")
        if not (count_text.isascii() and count_text.isdigit()) or int(count_text) == 0:
            raise WordFileError(number, f"bad count {count_text!r}")
        word = words.clean(word_text)
        if word is None:
            raise WordFileError(number, f"bad word {word_text!r}")
        if word in seen:
            raise WordFileError(number, f"{word!r} is listed twice")
        seen.add(word)
        pairs.append((word, int(count_text)))
    return pairs


def write(matches):
    """A word file holding matches, most searched first."""
    lines = [f"# words {len(matches)}"]
    for match in matches:
        lines.append(f"{match.count}\t{match.word}")
    return "\n".join(lines) + "\n"
