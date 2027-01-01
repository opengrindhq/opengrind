function alphabetTriangle(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        const skip = i - 1;
        const walked = skip + i;
        let letter = 'A';
        let row = '';
        for (let step = 0; step < walked; step++) {
            if (step >= skip) {
                row += letter;
            }
            letter = String.fromCharCode(letter.charCodeAt(0) + 1);
        }
        rows.push(row);
    }
    return rows;
}
