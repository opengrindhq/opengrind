/**
 * @param {number[]} citations
 * @return {number}
 */
function hIndex(citations) {
    const n = citations.length;
    for (let i = 0; i < n; i++) {
        const papers = n - i;  // the papers from i to the end; paper i has the fewest citations of them
        const c = citations[i];
        if (c >= papers) {
            return papers;
        }
    }
    return 0;
}
