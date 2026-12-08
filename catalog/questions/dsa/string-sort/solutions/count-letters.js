function sortString(s) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    let out = '';
    for (let i = 0; i < 26; i++) out += String.fromCharCode(97 + i).repeat(counts[i]);
    return out;
}
