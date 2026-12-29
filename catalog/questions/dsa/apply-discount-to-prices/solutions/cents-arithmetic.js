function discountPrices(sentence, discount) {
    const keep = 100 - discount; // cents left of every dollar
    const words = sentence.split(" ");
    for (let i = 0; i < words.length; i++) {
        const word = words[i];
        const digits = word.slice(1);
        const isPrice = word[0] === "$" && /^[0-9]+$/.test(digits);
        if (isPrice) {
            const cents = Number(digits) * keep;
            const dollars = Math.floor(cents / 100);
            const rest = cents % 100;
            words[i] = "$" + dollars + "." + String(rest).padStart(2, "0");
        }
    }
    return words.join(" ");
}
