function minOperations(queries) {
    let answer = 0;
    for (const [low, high] of queries) {
        let divisions = 0;
        for (let x = low; x <= high; x++) {
            let y = x;
            while (y > 0) {
                y = Math.floor(y / 4);
                divisions++;
            }
        }
        const operations = Math.floor((divisions + 1) / 2);  // two divisions each, an odd one alone
        answer += operations;
    }
    return answer;
}
