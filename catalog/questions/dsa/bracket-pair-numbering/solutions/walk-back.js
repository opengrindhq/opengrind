function numberBrackets(s) {
    const out = [];
    const paired = new Array(s.length).fill(false);
    let nextNumber = 1;
    for (let i = 0; i < s.length; i++) {
        if (s[i] === '(') {
            out.push(nextNumber);
            nextNumber++;
        } else {
            let j = i - 1;
            while (paired[j]) {
                j--;
            }
            out.push(out[j]);
            paired[i] = true;
            paired[j] = true;
        }
    }
    return out;
}
