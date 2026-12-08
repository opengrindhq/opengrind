import re


def defang_i_paddr(address):
    # Wrong on purpose: wraps a dot only after a part of two or more digits.
    return re.sub(r"(\d{2,})\.", r"\1[.]", address)
