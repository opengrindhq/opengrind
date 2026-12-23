function firstUniqChar(s) {
    for (let i = 0; i < s.length; i++) {
        const letter = s[i];
        let count = 0;
        for (const other of s) {  // reads the whole string
            if (other === letter) count++;
        }
        if (count === 1) return i;
    }
    return -1;
}
