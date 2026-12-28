function printVertically(s) {
    const words = s.split(" ");
    const longest = Math.max(...words.map((word) => word.length));
    const rows = [];
    for (let i = 0; i < longest; i++) {
        let padded = "";
        for (const word of words) {
            padded += i < word.length ? word[i] : " ";
        }
        const row = padded.replace(/ +$/, "");
        rows.push(row);
    }
    return rows;
}
