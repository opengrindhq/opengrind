function formatAuthors(authors) {
    // First, every author's numbered line.
    const out = [];
    authors.forEach((row, i) => out.push(`${i + 1}. ${row[0]}`));
    // Then slip each author's books in below that author's line.
    let at = 0;
    for (const row of authors) {
        at++;
        for (let position = 0; position < row.length - 1; position++) {
            const book = row[position + 1];
            const letter = String.fromCharCode(65 + position);
            out.splice(at, 0, `${letter}. ${book}`);
            at++;
        }
    }
    return out;
}
