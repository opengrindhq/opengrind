function encodeString(s) {
    const out = [];
    for (const ch of s) {
        const place = ch.charCodeAt(0) - 97;
        const vowel = ch === 'a' || ch === 'e' || ch === 'i' || ch === 'o' || ch === 'u';
        const moved = vowel ? (place + 1) % 26 : (place + 25) % 26;
        out.push(String.fromCharCode(97 + moved));
    }
    return out.join('');
}
