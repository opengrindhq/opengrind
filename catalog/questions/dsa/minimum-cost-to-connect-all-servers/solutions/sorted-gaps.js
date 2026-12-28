function minConnectCost(servers) {
    const ordered = [...servers].sort((a, b) => a - b);
    let total = 0;
    for (let i = 1; i < ordered.length; i++) {
        const left = ordered[i - 1], right = ordered[i];
        const gap = right - left;  // one link must cross from left to right
        total += gap;
    }
    return total;
}
