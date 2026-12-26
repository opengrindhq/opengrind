function sortSentence(s) {
    const words = s.split(" ");
    const ordered = [...words].sort((a, b) => Number(a[a.length - 1]) - Number(b[b.length - 1]));
    const answer = [];
    for (let i = 0; i < ordered.length; i++) {
        const word = ordered[i];
        const letters = word.slice(0, -1);
        answer.push(letters);
    }
    return answer.join(" ");
}
