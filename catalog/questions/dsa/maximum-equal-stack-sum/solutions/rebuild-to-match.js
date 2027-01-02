function maxEqualSum(stack1, stack2, stack3) {
    let best = 0;
    let total1 = 0;
    for (const item1 of stack1) {
        total1 += item1;
        // Build the other two up from the bottom until they reach total1.
        let total2 = 0, kept2 = 0;
        while (kept2 < stack2.length && total2 < total1) total2 += stack2[kept2++];
        let total3 = 0, kept3 = 0;
        while (kept3 < stack3.length && total3 < total1) total3 += stack3[kept3++];
        if (total2 === total1 && total3 === total1) best = total1;
    }
    return best;
}
