function largestGoodInteger(num) {
    let best = "";
    for (let i = 0; i + 2 < num.length; i++) {
        if (num[i] === num[i + 1] && num[i] === num[i + 2]) {
            const triple = num.slice(i, i + 3);
            if (triple > best) best = triple;
        }
    }
    return best;
}
