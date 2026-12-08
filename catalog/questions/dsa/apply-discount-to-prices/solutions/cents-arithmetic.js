function discountPrices(sentence, discount) {
    const keep = 100 - discount;
    return sentence
        .split(" ")
        .map((word) => {
            if (word.length < 2 || word[0] !== "$" || !/^[0-9]+$/.test(word.slice(1))) {
                return word;
            }
            const cents = Number(word.slice(1)) * keep;
            const dollars = Math.floor(cents / 100);
            const rest = String(cents % 100).padStart(2, "0");
            return `$${dollars}.${rest}`;
        })
        .join(" ");
}
