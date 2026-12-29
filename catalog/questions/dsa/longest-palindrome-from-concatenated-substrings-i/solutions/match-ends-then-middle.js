function longestPalindrome(s, t) {
    const [startsInS] = palindromesAt(s);
    const [, endsInT] = palindromesAt(t);
    let best = 0;
    // The joined word begins at s[i] and finishes at t[j].
    for (let i = 0; i < s.length; i++) {
        for (let j = 0; j < t.length; j++) {
            let left = i, right = j;
            while (left < s.length && right >= 0 && s[left] === t[right]) {
                left++;
                right--;
            }
            const pairs = left - i;
            // What is left for the middle comes from one string alone.
            const fromS = left < s.length ? startsInS[left] : 0;
            const fromT = right >= 0 ? endsInT[right] : 0;
            const middle = Math.max(fromS, fromT);
            const length = 2 * pairs + middle;
            best = Math.max(best, length);
        }
    }
    return best;
}

// The longest palindrome that starts at each letter, and the longest that ends at each letter.
function palindromesAt(text) {
    const starting = new Array(text.length).fill(0);
    const ending = new Array(text.length).fill(0);
    for (let center = 0; center < 2 * text.length - 1; center++) { // each letter, and each gap between two letters
        let left = Math.floor(center / 2);
        let right = left + (center % 2);
        while (left >= 0 && right < text.length && text[left] === text[right]) {
            const length = right - left + 1;
            starting[left] = Math.max(starting[left], length);
            ending[right] = Math.max(ending[right], length);
            left--;
            right++;
        }
    }
    return [starting, ending];
}
