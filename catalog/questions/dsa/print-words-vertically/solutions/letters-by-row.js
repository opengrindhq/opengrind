function printVertically(s) {
    const words = s.split(" ");
    const longest = Math.max(...words.map((w) => w.length));
    const rows = [];
    for (let i = 0; i < longest; i++) {
        let row = "";
        for (const w of words) {
            row += i < w.length ? w[i] : " ";
        }
        rows.push(row.replace(/ +$/, ""));
    }
    return rows;
}
