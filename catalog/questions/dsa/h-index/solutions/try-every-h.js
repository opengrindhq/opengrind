function hIndex(citations) {
    for (let h = citations.length; h >= 0; h--) {
        let reached = 0; // papers with at least h citations
        for (const c of citations) if (c >= h) reached++;
        if (reached >= h) return h;
    }
    return 0;
}
