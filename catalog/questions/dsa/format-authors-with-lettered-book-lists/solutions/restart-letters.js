function formatAuthors(authors) {
    const out = [];
    authors.forEach((row, i) => {
        const number = i + 1;
        out.push(`${number}. ${row[0]}`);
        // position counts the books before this one, so it starts at 0 for each author.
        for (let position = 0; position < row.length - 1; position++) {
            const book = row[position + 1];
            const letter = String.fromCharCode(65 + position);
            out.push(`${letter}. ${book}`);
        }
    });
    return out;
}
