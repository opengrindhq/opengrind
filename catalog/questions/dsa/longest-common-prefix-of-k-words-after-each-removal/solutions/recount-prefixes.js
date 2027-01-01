function longestCommonPrefix(words, k) {
    const answer = [];
    for (let w = 0; w < words.length; w++) {
        const shared = new Map(); // each prefix, with how many of the remaining words start with it
        let longest = 0;
        for (let other = 0; other < words.length; other++) {
            if (other === w) continue;
            const word = words[other];
            for (let end = 1; end <= word.length; end++) {
                const prefix = word.slice(0, end);
                shared.set(prefix, (shared.get(prefix) ?? 0) + 1);
                if (shared.get(prefix) >= k) longest = Math.max(longest, end);
            }
        }
        answer.push(longest);
    }
    return answer;
}
