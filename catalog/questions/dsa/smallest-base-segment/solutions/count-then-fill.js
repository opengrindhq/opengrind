function smallestBaseSegment(segmentSize, missingData) {
    const counts = new Array(26).fill(0);
    for (const ch of missingData) counts[ch.charCodeAt(0) - 97]++;
    if (counts.filter(c => c > 0).length > segmentSize) return "-1";
    let lo = 1, hi = missingData.length;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        let total = 0;
        for (const c of counts) total += Math.ceil(c / mid);
        if (total <= segmentSize) hi = mid; else lo = mid + 1;
    }
    const need = counts.map(c => Math.ceil(c / lo));
    let spare = segmentSize - need.reduce((a, b) => a + b, 0);
    const out = [];
    for (let pos = 0; pos < segmentSize; pos++) {
        if (spare > 0 || need[0] > 0) {
            if (need[0] > 0) need[0]--; else spare--;
            out.push('a');
        } else {
            let i = 0;
            while (need[i] === 0) i++;
            need[i]--;
            out.push(String.fromCharCode(97 + i));
        }
    }
    return out.join('');
}
