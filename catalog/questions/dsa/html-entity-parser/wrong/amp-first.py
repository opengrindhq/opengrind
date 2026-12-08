def entity_parser(text: str) -> str:
    # Wrong on purpose: the ampersand code is replaced first, so its output can start another code.
    for code, char in [("&amp;", "&"), ("&quot;", '"'), ("&apos;", "'"), ("&gt;", ">"), ("&lt;", "<"), ("&frasl;", "/")]:
        text = text.replace(code, char)
    return text
