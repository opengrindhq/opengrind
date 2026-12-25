function minTour(dist) {
    const n = dist.length;
    const visited = new Array(n).fill(false);
    visited[0] = true;
    let best = -1;

    // `count` cities are visited, we stand in `here`, and the legs so far cost `out`. Try each unvisited city next.
    function place(count, here, out) {
        if (count === n) {
            const home = dist[here][0];
            const total = out + home;
            if (best < 0 || total < best) best = total;
            return;
        }
        for (let city = 1; city < n; city++) {
            if (visited[city]) continue;
            visited[city] = true;
            place(count + 1, city, out + dist[here][city]);
            visited[city] = false;
        }
    }

    place(1, 0, 0);
    return best;
}
