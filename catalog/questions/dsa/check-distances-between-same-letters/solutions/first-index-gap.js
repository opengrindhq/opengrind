function checkDistances(s, distance) {
    const first = new Array(26).fill(-1);
    for (let i = 0; i < s.length; i++) {
        const k = s.charCodeAt(i) - 97;
        if (first[k] === -1) {
            first[k] = i;
        } else {
            const between = i - first[k] - 1;
            const asked = distance[k];
            if (between !== asked) {
                return false;
            }
        }
    }
    return true;
}
