function maxRepOpt1(text) {
    const total = new Array(26).fill(0);
    for (let i = 0; i < text.length; i++) total[text.charCodeAt(i) - 97]++;
    let best = 0;
    for (let letter = 0; letter < 26; letter++) {
        const copies = total[letter]; // how many of this letter the whole text has
        if (copies === 0) continue;
        let left = 0, others = 0; // others: letters in the window that aren't `letter`
        for (let right = 0; right < text.length; right++) {
            if (text.charCodeAt(right) - 97 !== letter) others++;
            while (others > 1) {
                if (text.charCodeAt(left) - 97 !== letter) others--;
                left++;
            }
            const size = right - left + 1;
            const length = Math.min(size, copies); // a swap can't add copies the text doesn't have
            best = Math.max(best, length);
        }
    }
    return best;
}
