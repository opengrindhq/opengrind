"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

NAMES = ["A", "BB", "CCC", "DDDD", "EEEEE", "FFFFFF", "GHIJKLMNO"]
TEXT = "abc xyz 123.![]/>"
CDATA_TEXT = "<>abc x"


def nested_snippet(rng):
    # A random well-formed snippet of about 450 characters: plain text, nested tag pairs and CDATA sections.
    stack = [NAMES[rng.int(0, 6)]]
    parts = ["<" + stack[0] + ">"]
    length = len(parts[0])
    while True:
        need = sum(len(name) + 3 for name in stack)
        if length + need > 440:
            break
        action = rng.int(0, 9)
        if action <= 3:
            piece = "".join(TEXT[rng.int(0, len(TEXT) - 1)] for _ in range(rng.int(1, 8)))
        elif action <= 5 and len(stack) < 8:
            name = NAMES[rng.int(0, 6)]
            stack.append(name)
            piece = "<" + name + ">"
        elif action <= 7 and len(stack) > 1:
            piece = "</" + stack.pop() + ">"
        elif action == 8:
            body = "".join(CDATA_TEXT[rng.int(0, len(CDATA_TEXT) - 1)] for _ in range(rng.int(1, 10)))
            piece = "<![CDATA[" + body + "]]>"
        else:
            piece = "x"
        parts.append(piece)
        length += len(piece)
    while stack:
        parts.append("</" + stack.pop() + ">")
    return {"code": "".join(parts)}


def broken_snippet(rng):
    # The same kind of snippet, with its first end tag renamed so that it no longer matches.
    stack = [NAMES[rng.int(0, 6)]]
    parts = ["<" + stack[0] + ">"]
    length = len(parts[0])
    while True:
        need = sum(len(name) + 3 for name in stack)
        if length + need > 440:
            break
        action = rng.int(0, 9)
        if action <= 3:
            piece = "".join(TEXT[rng.int(0, len(TEXT) - 1)] for _ in range(rng.int(1, 8)))
        elif action <= 5 and len(stack) < 8:
            name = NAMES[rng.int(0, 6)]
            stack.append(name)
            piece = "<" + name + ">"
        elif action <= 7 and len(stack) > 1:
            piece = "</" + stack.pop() + ">"
        elif action == 8:
            body = "".join(CDATA_TEXT[rng.int(0, len(CDATA_TEXT) - 1)] for _ in range(rng.int(1, 10)))
            piece = "<![CDATA[" + body + "]]>"
        else:
            piece = "x"
        parts.append(piece)
        length += len(piece)
    while stack:
        parts.append("</" + stack.pop() + ">")
    code = "".join(parts)
    return {"code": code.replace("</", "</ZZ", 1)}
