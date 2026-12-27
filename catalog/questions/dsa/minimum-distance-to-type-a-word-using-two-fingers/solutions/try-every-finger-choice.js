const FREE = "free"; // a finger that is not on any key yet

function minimumDistance(word) {
    function gap(a, b) {
        if (a === FREE) return 0; // the first key press costs nothing
        const x = a.charCodeAt(0) - 65, y = b.charCodeAt(0) - 65;
        return Math.abs(Math.floor(x / 6) - Math.floor(y / 6)) + Math.abs(x % 6 - y % 6);
    }

    function cheapest(i, last, other) {
        // One finger rests on `last`, the letter just typed. The other finger rests on `other`.
        if (i === word.length) return 0;
        const key = word[i];
        let mover = last; // the finger that typed the letter before moves on
        let move = gap(mover, key);
        const keep = move + cheapest(i + 1, key, other);
        mover = other; // or the other finger moves, and `last` is where a finger stays behind
        move = gap(mover, key);
        const swap = move + cheapest(i + 1, key, last);
        const result = Math.min(keep, swap);
        return result;
    }

    return cheapest(1, word[0], FREE);
}
