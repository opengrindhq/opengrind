function numMusicPlaylists(n, goal, k) {
    let count = 0;

    function extend(history) {
        if (history.length === goal) {
            const used = new Set(history).size;
            if (used === n) count++;
            return;
        }
        for (let song = 1; song <= n; song++) {
            const last = history.lastIndexOf(song);
            if (last >= 0) {
                const others = new Set(history.slice(last + 1)).size;
                if (others < k) continue;
            }
            extend([...history, song]);
        }
    }

    extend([]);
    return count % 1000000007;
}
