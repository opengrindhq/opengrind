function longestSubsequence(s, k) {
    let kept = 0, value = 0;
    for (let i = s.length - 1; i >= 0; i--) {
        // A one kept now is worth two to the power of the characters kept after it. No weight past 2^31 can fit.
        const weight = 2 ** Math.min(kept, 31);
        if (s[i] === '0') {
            // A zero adds length and no value, so it is always kept.
            kept++;
        } else if (value + weight <= k) {
            value += weight;
            kept++;
        }
    }
    return kept;
}
