function formatAuthors(authors) {
    const out = [];
    authors.forEach((row, i) => {
        out.push(`${i + 1}. ${row[0]}`);
        for (let j = 1; j < row.length; j++) {
            out.push(`${String.fromCharCode(65 + j - 1)}. ${row[j]}`);
        }
    });
    return out;
}
