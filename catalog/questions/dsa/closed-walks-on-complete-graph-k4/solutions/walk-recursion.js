function countClosedWalks(n) {
    function walks(vertex, stepsLeft) {
        if (stepsLeft === 0) return vertex === 0 ? 1 : 0;
        let total = 0;
        for (let nxt = 0; nxt < 4; nxt++) {
            if (nxt !== vertex) total += walks(nxt, stepsLeft - 1);
        }
        return total;
    }
    return walks(0, n) % 1000000007;
}
