function isPalindrome(s) {
    const isCounted = (c) => /[a-z0-9]/i.test(c);
    const cleaned = [];
    for (const ch of s) {
        if (isCounted(ch)) {
            cleaned.push(ch.toLowerCase());
        }
    }
    const backwards = [...cleaned].reverse();
    return cleaned.join("") === backwards.join("");
}
