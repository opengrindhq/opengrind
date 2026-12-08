function allStrings(chars) {
    const result = [];
    const used = new Array(chars.length).fill(false);
    const current = [];

    function extend() {
        if (current.length >= 3) result.push(current.join(''));
        for (let i = 0; i < chars.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            current.push(chars[i]);
            extend();
            current.pop();
            used[i] = false;
        }
    }

    extend();
    return result;
}
