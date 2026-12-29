function discountPrices(sentence, discount) {
    const keep = 100 - discount;
    let start = 0;
    while (start < sentence.length) {
        let end = start;
        while (end < sentence.length && sentence[end] !== " ") end++;
        const word = sentence.slice(start, end);
        let newWord = word;
        const isPrice = word[0] === "$" && /^[0-9]+$/.test(word.slice(1));
        if (isPrice) {
            const cents = Number(word.slice(1)) * keep;
            newWord = "$" + Math.floor(cents / 100) + "." + String(cents % 100).padStart(2, "0");
            const front = sentence.slice(0, start);
            const back = sentence.slice(end);
            sentence = front + newWord + back; // copies every character
        }
        start += newWord.length + 1; // past the new word and its space
    }
    return sentence;
}
