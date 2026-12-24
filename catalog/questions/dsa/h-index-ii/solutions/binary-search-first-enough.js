/**
 * @param {number[]} citations
 * @return {number}
 */
function hIndex(citations) {
    const n = citations.length;
    let lo = 0, hi = n;  // the first position that passes the test lies in [lo, hi]; n means none passes
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const papers = n - mid;  // the papers from mid to the end; the paper at mid has the fewest citations of them
        // Once this passes at a position, it passes at every later one, because the list is sorted.
        if (citations[mid] >= papers) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return n - lo;
}
