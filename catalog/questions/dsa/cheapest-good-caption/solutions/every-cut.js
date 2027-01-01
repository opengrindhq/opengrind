function minCostGoodCaption(caption) {
    // The cheapest good text for rest, as [cost, text]. The first in dictionary order wins a tie.
    function finish(rest) {
        if (rest.length === 0) return [0, ""];
        let best = Infinity, bestText = "";
        for (let size = 3; size <= rest.length; size++) {
            const left = rest.length - size;
            if (left === 1 || left === 2) continue; // too few letters left to make a run
            const letter = [...rest.slice(0, size)].sort()[(size - 1) >> 1]; // the middle letter is the cheapest to match
            let price = 0;
            for (let j = 0; j < size; j++) price += Math.abs(rest.charCodeAt(j) - letter.charCodeAt(0));
            const block = letter.repeat(size);
            const [later, tail] = finish(rest.slice(size));
            const total = price + later, text = block + tail;
            if (total < best || (total === best && text < bestText)) {
                best = total;
                bestText = text;
            }
        }
        return [best, bestText];
    }
    return finish(caption)[1];
}
