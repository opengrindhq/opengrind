function isItPossible(word1, word2) {
    const count1 = new Array(26).fill(0);
    const count2 = new Array(26).fill(0);
    for (const ch of word1) count1[ch.charCodeAt(0) - 97]++;
    for (const ch of word2) count2[ch.charCodeAt(0) - 97]++;
    const distinct1 = count1.filter(c => c > 0).length;
    const distinct2 = count2.filter(c => c > 0).length;
    for (let out1 = 0; out1 < 26; out1++) {
        if (count1[out1] === 0) continue;
        for (let out2 = 0; out2 < 26; out2++) {
            if (count2[out2] === 0) continue;
            let lost1 = 0, gained1 = 0, lost2 = 0, gained2 = 0;
            if (out1 !== out2) {
                if (count1[out1] === 1) lost1 = 1;
                if (count1[out2] === 0) gained1 = 1;
                if (count2[out2] === 1) lost2 = 1;
                if (count2[out1] === 0) gained2 = 1;
            }
            const new1 = distinct1 - lost1 + gained1;
            const new2 = distinct2 - lost2 + gained2;
            if (new1 === new2) return true;
        }
    }
    return false;
}
