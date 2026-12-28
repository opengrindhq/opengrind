function xorGame(nums) {
    function moverWins(board) {
        let total = 0;
        for (const x of board) total ^= x;
        if (total === 0) return true;
        for (let i = 0; i < board.length; i++) {
            const rest = [...board.slice(0, i), ...board.slice(i + 1)];
            const otherWins = moverWins(rest);
            if (!otherWins) return true;
        }
        return false;
    }

    return moverWins(nums);
}
