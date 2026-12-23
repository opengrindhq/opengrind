function shareStretch(start1, end1, start2, end2) {
    // The second span may lie wholly before the first, or wholly after it. Meeting at one point counts as apart.
    const notBefore = start1 < end2;
    const notAfter = start2 < end1;
    return notBefore && notAfter;
}

function isRectangleOverlap(rec1, rec2) {
    const [left1, bottom1, right1, top1] = rec1;
    const [left2, bottom2, right2, top2] = rec2;
    const across = shareStretch(left1, right1, left2, right2);
    const up = shareStretch(bottom1, top1, bottom2, top2);
    return across && up;
}
