def entity_parser(text: str) -> str:
    # Wrong on purpose: the ampersand code is replaced first, so its output can start another code.
    codes = [("&amp;", "&"), ("&quot;", '"'), ("&apos;", "'"), ("&gt;", ">"), ("&lt;", "<"), ("&frasl;", "/")]
    for code, char in codes:
        text = text.replace(code, char)
    return text
