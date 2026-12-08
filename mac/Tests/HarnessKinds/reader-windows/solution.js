function scan(reader) {
    const out = [];
    for (let i = 0; i + 3 < reader.length(); i++) out.push(reader.query(i, i + 1, i + 2, i + 3));
    return out;
}
