function sortLetters(s) {
    const upper = [], lower = [];
    for (const c of s) {
        if (c >= 'A' && c <= 'Z') upper.push(c);
        else if (c >= 'a' && c <= 'z') lower.push(c);
    }
    upper.sort();
    lower.sort();
    const letters = upper.concat(lower);
    let k = 0;
    return s.split('').map(c => ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) ? letters[k++] : c).join('');
}
