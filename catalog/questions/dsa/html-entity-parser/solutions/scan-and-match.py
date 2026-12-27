def entity_parser(text: str) -> str:
    codes = {"&quot;": '"', "&apos;": "'", "&amp;": "&", "&gt;": ">", "&lt;": "<", "&frasl;": "/"}
    out = []
    i = 0
    while i < len(text):
        matched = False
        if text[i] == "&":
            for size in range(4, 8):  # every code is 4 to 7 characters long
                end = i + size
                piece = text[i:end]
                if piece in codes:
                    out.append(codes[piece])
                    i = end
                    matched = True
                    break
        if not matched:
            out.append(text[i])
            i += 1
    return "".join(out)
