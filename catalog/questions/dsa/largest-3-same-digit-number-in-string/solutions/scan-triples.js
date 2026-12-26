function largestGoodInteger(num) {
    let best = "";
    for (let i = 0; i + 2 < num.length; i++) {
        const block = num.slice(i, i + 3);
        if (num[i] === num[i + 1] && num[i] === num[i + 2] && block > best) best = block;
    }
    return best;
}
