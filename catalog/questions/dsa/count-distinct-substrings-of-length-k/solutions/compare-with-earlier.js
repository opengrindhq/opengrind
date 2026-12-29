function countDistinctSubstrings(password, k) {
    let count = 0;
    for (let i = 0; i + k <= password.length; i++) {
        const end = i + k;
        const piece = password.substring(i, end);
        let twin = -1;
        for (let j = 0; j < i; j++) {
            if (password.startsWith(piece, j)) {
                twin = j;
                break;
            }
        }
        if (twin === -1) {
            count++;
        }
    }
    return count;
}
