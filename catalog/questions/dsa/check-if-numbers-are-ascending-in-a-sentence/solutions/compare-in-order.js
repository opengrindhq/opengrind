function areNumbersAscending(s) {
    const tokens = s.split(" ");
    let previous = -1;  // smaller than every number, so the first one always passes
    for (const token of tokens) {
        const isNumber = token[0] >= "0" && token[0] <= "9";
        if (isNumber) {
            const value = Number(token);
            if (value <= previous) return false;
            previous = value;
        }
    }
    return true;
}
