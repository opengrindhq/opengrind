function encodeString(s) {
    const out = [];
    for (const ch of s) {
        let pos = ch.charCodeAt(0) - 97;
        const vowel = ch === 'a' || ch === 'e' || ch === 'i' || ch === 'o' || ch === 'u';
        pos = vowel ? (pos + 1) % 26 : (pos + 25) % 26;
        out.push(String.fromCharCode(97 + pos));
    }
    return out.join('');
}
