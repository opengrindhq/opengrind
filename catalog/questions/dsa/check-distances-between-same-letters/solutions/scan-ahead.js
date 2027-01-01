function checkDistances(s, distance) {
    for (let i = 0; i < s.length; i++) {
        let between = 0;
        let j = i + 1;
        while (j < s.length && s[j] !== s[i]) {
            between++;
            j++;
        }
        const asked = distance[s.charCodeAt(i) - 97];
        if (j < s.length && between !== asked) {
            return false;
        }
    }
    return true;
}
