function maxRepOpt1(text) {
    const total = new Array(26).fill(0);
    for (let i = 0; i < text.length; i++) total[text.charCodeAt(i) - 97]++;
    let best = 0;
    for (let letter = 0; letter < 26; letter++) {
        if (total[letter] === 0) continue;
        let left = 0, others = 0;
        for (let right = 0; right < text.length; right++) {
            if (text.charCodeAt(right) - 97 !== letter) others++;
            while (others > 1) {
                if (text.charCodeAt(left) - 97 !== letter) others--;
                left++;
            }
            best = Math.max(best, Math.min(right - left + 1, total[letter]));
        }
    }
    return best;
}
