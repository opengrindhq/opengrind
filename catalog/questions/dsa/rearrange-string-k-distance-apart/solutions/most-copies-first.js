function rearrangeString(s, k) {
    if (k <= 1) return s;
    // JavaScript has no heap built in. With only 26 letters, scanning them all for the best allowed one is fast enough.
    const left = new Array(26).fill(0);  // copies of each letter still to place
    for (const ch of s) left[ch.charCodeAt(0) - 97]++;
    const last = new Array(26).fill(-k);  // the place each letter last went in
    const out = [];
    for (let place = 0; place < s.length; place++) {
        let best = -1;
        for (let c = 0; c < 26; c++) {
            const allowed = left[c] > 0 && place - last[c] >= k;
            if (allowed && (best === -1 || left[c] > left[best])) best = c;
        }
        if (best === -1) return "";
        out.push(String.fromCharCode(97 + best));
        left[best]--;
        last[best] = place;
    }
    return out.join("");
}
