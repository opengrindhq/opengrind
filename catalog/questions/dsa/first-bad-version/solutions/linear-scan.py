def first_bad_version(n):
    version = 1
    while not is_bad_version(version):
        version += 1
    return version
