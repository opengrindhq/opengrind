function minConnectCost(servers) {
    let lo = servers[0], hi = servers[0];
    for (const s of servers) {
        if (s < lo) lo = s;
        if (s > hi) hi = s;
    }
    // The gaps between neighbours fill the line from lo to hi exactly once.
    return hi - lo;
}
