function smallestBaseSegment(segmentSize, missingData) {
    const counts = new Array(26).fill(0);
    for (const ch of missingData) counts[ch.charCodeAt(0) - 97]++;
    if (counts.filter(c => c > 0).length > segmentSize) return "-1";

    let copies = 0;
    let total = segmentSize + 1;
    let must = "";
    while (total > segmentSize) {
        copies++;
        must = "";
        for (let i = 0; i < 26; i++) {
            // What one copy must hold: the count split over the copies, rounded up.
            const share = Math.ceil(counts[i] / copies);
            must += String.fromCharCode(97 + i).repeat(share);
        }
        total = must.length;
    }
    return "a".repeat(segmentSize - total) + must;
}
