function longestSubsequence(s, k) {
    let kept = 0, value = 0;
    for (let i = s.length - 1; i >= 0; i--) {
        if (s[i] === '0') {
            // A zero adds length and no value, so it is always kept.
            kept++;
        } else if (kept < 31 && value + 2 ** kept <= k) {
            // A one kept now is worth two to the power of the characters kept after it.
            value += 2 ** kept;
            kept++;
        }
    }
    return kept;
}
