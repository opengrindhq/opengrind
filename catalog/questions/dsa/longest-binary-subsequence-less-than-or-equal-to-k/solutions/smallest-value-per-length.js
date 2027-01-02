function longestSubsequence(s, k) {
    // best[c] is the smallest value of c kept characters taken from the end of s. Anything above k is capped.
    const cap = k + 1;
    const best = new Array(s.length + 1).fill(cap);
    best[0] = 0;
    let longest = 0;
    for (let i = s.length - 1; i >= 0; i--) {
        // Go down in length so each step reads the length below it from before this character was added.
        for (let c = longest + 1; c > 0; c--) {
            // A one with c - 1 kept characters after it. No weight past 2^31 can fit.
            const weight = 2 ** Math.min(c - 1, 31);
            const value = best[c - 1] + (s[i] === '1' ? weight : 0);
            if (value < best[c]) {
                best[c] = value;
                longest = Math.max(longest, c);
            }
        }
    }
    return longest;
}
