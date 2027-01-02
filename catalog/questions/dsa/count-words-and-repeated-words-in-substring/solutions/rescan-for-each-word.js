function reportWords(text, start, end) {
    const words = text.slice(start, end).split(' ').filter(w => w.length > 0);
    const repeated = [];
    for (let i = 0; i < words.length; i++) {
        const word = words[i];
        let count = 0;
        for (const other of words) if (other === word) count++;
        if (count > 1 && !repeated.includes(word)) repeated.push(word);
    }
    repeated.sort();
    return [String(words.length), ...repeated];
}
