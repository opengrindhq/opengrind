function hIndex(citations) {
    const ranked = [...citations].sort((a, b) => b - a);
    let h = 0;
    for (let position = 1; position <= ranked.length; position++) {
        const count = ranked[position - 1];
        if (count >= position) h = position;
    }
    return h;
}
