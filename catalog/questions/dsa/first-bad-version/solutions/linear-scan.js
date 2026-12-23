function firstBadVersion(n) {
    let version = 1;
    while (true) {
        const isBad = isBadVersion(version);
        if (isBad) return version;
        version += 1;
    }
}
