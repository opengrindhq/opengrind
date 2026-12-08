function minimumDeletions(s) {
    let deletions = 0;
    let bSeen = 0;
    for (const ch of s) {
        if (ch === "b") {
            bSeen++;
        } else {
            deletions = Math.min(deletions + 1, bSeen);
        }
    }
    return deletions;
}
