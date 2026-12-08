function canConstruct(ransomNote, magazine) {
    const available = new Array(26).fill(0);
    for (const c of magazine) available[c.charCodeAt(0) - 97]++;
    for (const c of ransomNote) {
        if (--available[c.charCodeAt(0) - 97] < 0) return false;
    }
    return true;
}
