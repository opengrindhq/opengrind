function countChar(s, c) {
    const counted = new Array(s.length).fill(false);
    let count = 0;
    let found = true;
    while (found) {
        found = false;
        for (let i = 0; i < s.length; i++) {
            if (s[i] === c && !counted[i]) {
                counted[i] = true;
                count++;
                found = true;
                break;
            }
        }
    }
    return count;
}
