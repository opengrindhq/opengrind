def entity_parser(text: str) -> str:
    codes = {"&quot;": '"', "&apos;": "'", "&amp;": "&", "&gt;": ">", "&lt;": "<", "&frasl;": "/"}
    out = []
    i = 0
    while i < len(text):
        if text[i] == "&":
            for size in range(4, 8):  # every code is 4 to 7 characters long
                if text[i:i + size] in codes:
                    out.append(codes[text[i:i + size]])
                    i += size
                    break
            else:
                out.append("&")
                i += 1
        else:
            out.append(text[i])
            i += 1
    return "".join(out)
