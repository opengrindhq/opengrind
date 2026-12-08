def compare_version(version1: str, version2: str) -> int:
    # Wrong on purpose: compares the lists of revisions directly, so a longer list always looks larger.
    a = [int(part) for part in version1.split(".")]
    b = [int(part) for part in version2.split(".")]
    return (a > b) - (a < b)
