function longestBuiltString(x, y, z) {
    let aa = x, bb = y, ab = z; // pieces left of each kind
    const laid = [];
    let last = "";
    while (true) {
        let piece = "";
        if (last === "AA") {
            // Only BB can follow AA.
            if (bb > 0) piece = "BB";
        } else if (last === "" && y > x) {
            // BB can only be first or follow an AA, so a spare BB goes first.
            piece = "BB";
        } else if (ab > 0) {
            piece = "AB";
        } else if (aa > 0) {
            piece = "AA";
        }
        if (piece === "") break;
        if (piece === "AA") aa--;
        else if (piece === "BB") bb--;
        else ab--;
        laid.push(piece);
        last = piece;
    }
    return 2 * laid.length;
}
