function maximumLengthSubstring(s) {
    const counts = new Array(26).fill(0);
    let left = 0, best = 0;
    for (let right = 0; right < s.length; right++) {
        const c = s.charCodeAt(right) - 97;
        counts[c]++;
        while (counts[c] > 2) {
            counts[s.charCodeAt(left) - 97]--;
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
