function minimumDeletions(s) {
    let deletions = 0;  // fewest deletions that balance the part read so far
    let bSeen = 0;  // the b's read so far
    for (const ch of s) {
        if (ch === "b") {
            bSeen++;  // a b at the end always fits, so it costs nothing yet
        } else {
            const deleteThis = deletions + 1;  // this a goes, on top of the best so far
            const keepThis = bSeen;  // this a stays, so every b before it goes
            deletions = Math.min(deleteThis, keepThis);
        }
    }
    return deletions;
}
