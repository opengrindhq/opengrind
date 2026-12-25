function takeCharacters(s, k) {
    const n = s.length;
    const total = [0, 0, 0];
    for (const ch of s) total[ch.charCodeAt(0) - 97]++;
    if (total[0] < k || total[1] < k || total[2] < k) return -1;
    const allowed = [total[0] - k, total[1] - k, total[2] - k];
    const counts = [0, 0, 0];
    let left = 0, widest = 0;
    for (let right = 0; right < n; right++) {
        const letter = s[right];
        const i = letter.charCodeAt(0) - 97;
        counts[i]++;
        // The untaken middle may not hold more than total - k of any letter.
        while (counts[i] > allowed[i]) {
            const dropped = s[left];
            counts[dropped.charCodeAt(0) - 97]--;
            left++;
        }
        const length = right - left + 1;
        widest = Math.max(widest, length);
    }
    return n - widest;
}
