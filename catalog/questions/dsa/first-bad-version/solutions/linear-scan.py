def first_bad_version(n):
    version = 1
    while True:
        is_bad = is_bad_version(version)
        if is_bad:
            return version
        version += 1
