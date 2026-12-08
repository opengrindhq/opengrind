function rearrangeString(s, k) {
    if (k <= 1) return s;
    // JavaScript has no heap built in. With only 26 letters, scanning them for the best allowed one is fast enough,
    // and it makes the same choices as the heap: most copies left, then the smaller letter.
    const left = new Array(26).fill(0);
    for (const ch of s) left[ch.charCodeAt(0) - 97]++;
    const last = new Array(26).fill(-k);  // the position each letter was last placed at
    const out = [];
    for (let i = 0; i < s.length; i++) {
        let best = -1;
        for (let c = 0; c < 26; c++) {
            if (left[c] > 0 && i - last[c] >= k && (best === -1 || left[c] > left[best])) best = c;
        }
        if (best === -1) return "";
        out.push(String.fromCharCode(97 + best));
        left[best]--;
        last[best] = i;
    }
    return out.join("");
}
