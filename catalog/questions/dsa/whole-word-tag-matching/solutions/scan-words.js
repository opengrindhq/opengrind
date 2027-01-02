function wholeWordTags(sentence, tags) {
    const words = sentence.toLowerCase().split(" ").filter(word => word.length > 0);
    const result = [];
    for (const tag of tags) {
        const lowered = tag.toLowerCase();
        for (let i = 0; i < words.length; i++) {
            if (words[i] === lowered) {
                result.push(tag);
                break;
            }
        }
    }
    return result;
}
