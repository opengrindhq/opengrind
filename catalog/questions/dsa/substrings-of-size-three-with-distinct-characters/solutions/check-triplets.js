function countGoodSubstrings(s) {
    let count = 0;
    for (let i = 0; i <= s.length - 3; i++) {
        const first = s[i];
        const second = s[i + 1];
        const third = s[i + 2];
        if (first !== second && first !== third && second !== third) {
            count++;
        }
    }
    return count;
}
